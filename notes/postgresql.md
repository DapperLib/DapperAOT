# PostgreSQL: build-time SQL rewriting

A direction, not yet started: have the generator do at build time what Npgsql does to every
command at runtime, so hard-coded `@name` SQL reaches the driver already in PostgreSQL's native
form. Multi-statement SQL is split into an `NpgsqlBatch`. Nothing has to be rewritten at
runtime, and nothing in the consumer's SQL has to change.

The framing that keeps this honest: the goal is **not** "Npgsql does no parsing". It is
**"Npgsql would have produced exactly this, so it can skip the work."** The rewrite is a
promise of equivalence, and every rule below follows from keeping it.

This sits alongside [provider-specialization.md](provider-specialization.md) (a performance
direction for what we emit against a known provider) and [tokens.md](tokens.md) (Dapper's own
string-token rewrites). Phase 2 here is a natural first consumer of that note's "emit end-to-end
method bodies" major.

## What Npgsql does at runtime

Read from `NpgsqlCommand.ProcessRawQuery` and `NpgsqlParameterCollection.ProcessParameters` on
Npgsql `main`, 2026-12-05. Per-version differences across 6-10 are not checked ❓.

- **Placeholder mode is decided per command** from the parameters: `NoParameters`,
  `Positional` (every parameter unnamed), `Named`, or `Mixed`.
- **`Positional`**: the text is sent as-is, with no parse, no rewrite and no reordering.
- **`Named`**: the text is parsed. `@x` and `:x` become `$n`, a name used twice maps to one `$n`,
  and semicolon-separated statements are split into an internal batch ("legacy batching"). The
  parser is aware of `standard_conforming_strings`.
- **`NoParameters` on a plain command**: still parsed while rewriting is enabled, because the
  text may contain semicolons. **Inside an `NpgsqlBatch`** it is sent raw.
- **`Mixed`** throws for `CommandType.Text` ("Mixing named and positional parameters isn't
  supported").
- **Output parameters are rejected in positional mode** unless the command is a stored procedure.
  Multi-query commands cannot have output parameters either.
- **A positional command holding several statements** is sent whole, and PostgreSQL rejects it.
- **`Npgsql.EnableSqlRewriting=false`** (an AppContext switch, read once at startup): named
  parameters throw, and nothing is split. Neither the 6.0 notes nor the code ties the switch to
  trimming or AOT.
- **Each `NpgsqlBatchCommand` is processed independently**, with its own parameters. A batch
  command with unnamed parameters and `$1` placeholders is sent raw. #84 found that a parameter
  object cannot be shared between batch commands.
- Prepared commands skip `ProcessRawQuery` ❓ (not verified). If true, the parsing saving
  matters most on the unprepared path, which is our default.

## What exists in Dapper.AOT already

- **Provider detection.** `Inspection.cs` maps `NpgsqlConnection`/`NpgsqlCommand` to
  `SqlSyntax.PostgreSql`, and `[SqlSyntax]` or the global option covers call sites whose static
  type does not say.
- **A way to emit our own SQL text.** `fixedSql` in `DapperInterceptorGenerator.cs` already
  replaces the caller's `sql` with a literal.
- **Constant SQL.** Every text call site we intercept has build-time-constant SQL; interpolated
  and concatenated SQL is diagnosed (DAP241/DAP242) rather than intercepted.
- **SQL analysis only for T-SQL.** `ValidateSql` returns early for every syntax except
  `SqlServer`, so beyond T-SQL there is nothing but the `[?@:$]` regex in `SqlTools.cs`, which is
  not safe for PostgreSQL. Anything built here is **net-new coverage** for those dialects.
- **Prior art in #84** (2023, open, `npgsql-rewrite`): a `GeneralSqlParser` (~560 lines), a
  hand-written proof that the batch form works (`NpgsqlRewriteManual.cs`), and a `UnifiedBatch`
  bolted onto `CommandFactory`. That last part touched ~1,000 lines of runtime and stalled at
  "generalise to the remaining paths". The parser and the proof are worth harvesting; the
  runtime approach is the lesson.

## Design rules

1. **Npgsql's parser is the specification.** For any constant SQL, our output must match what
   Npgsql's own parser produces: the same statements and the same placeholder-to-`$n` mapping.
   Dapper's own rule (members referenced by the `[?@:$]` regex) still decides which members bind.
   Test this by **differential tests against Npgsql's internal `SqlQueryParser`**, reached by
   reflection in test code only, over a corpus (our tests, the PostgreSQL SQL in the Dapper
   suite) plus fuzzed input. We do not re-derive a specification.
2. **The tokenizer knows PostgreSQL's lexical traps.** It handles:
   - `'...'` strings, `E'...'` escape strings and `$tag$...$tag$` dollar quoting;
   - `"identifiers"`, `--` comments and nested `/* */` comments;
   - `::` casts, which are not `:name` parameters;
   - `@>`, `<@`, `@@` and the jsonb `?` / `?|` / `?&` operators;
   - existing `$1` placeholders.

   It assumes `standard_conforming_strings=on`, the server default since 9.1.
3. **When in doubt, decline.** Declining means emitting exactly what is emitted today, so it is
   always safe. Triggers include:
   - a backslash inside a plain `'...'` string;
   - `BEGIN ATOMIC` bodies, which contain inner semicolons;
   - a placeholder with no corresponding member;
   - `$1` mixed with `@x`;
   - anything the differential corpus has not covered.
4. **A runtime guard picks the text.** `$1` SQL is invalid on every other provider, and
   `[SqlSyntax(PostgreSql)]` is a claim, not proof. So emit both texts and choose with
   `cmd is NpgsqlCommand`, testing the command rather than the connection, as
   provider-specialization.md argues. Wrapped commands (MiniProfiler and similar) fail the test
   and keep today's named path, which Npgsql still rewrites underneath: correct, just not faster.
5. **Npgsql features are detected by symbol, never by package version.** `NpgsqlBatch`
   resolving means Npgsql 6 or later, where raw mode means what is described above. If it does
   not resolve, the rewrite is not emitted. Down-level TFMs have no `DbBatch`, so multi-statement
   SQL stays named there.

## What declines at first

- output and return parameters (positional mode forbids them);
- `CommandType.StoredProcedure` (Npgsql handles these itself);
- deferred parameter maps (`?`, e.g. `DynamicParameters`) and `ICustomQueryParameter` members;
- `in @ids` *syntax*: see [List parameters](#list-parameters-in-ids) below. Enumerable members
  themselves do **not** need to decline;
- `{=literal}` tokens, until literal injection lands (tokens.md §3).

## Phases

**Phase 1: tokenizer and single-statement positional rewrite, on the current factory shape.**

- Add a shared tokenizer to the analyzer project, plus the differential harness against Npgsql.
  The lexer is the risky part, so it comes first.
- Add an equatable `SqlPlan { Statements[{ Text, ParamOrder }] }` to the success state, and add
  it to the factory grouping key: positional order now depends on the SQL as well as on
  `ParamPlan` and the map.
- The factory's `GetCommand` swaps in the rewritten text under the type test. `AddParameters`
  emits unnamed parameters in `$n` order; a member referenced twice gets one parameter with its
  `$k` reused.
- Enumerable members become one positional array parameter on the Npgsql arm, as vanilla does
  there (see [List parameters](#list-parameters-in-ids)).
- The cheap analyzer diagnostics come out of the same tokenizer: placeholder with no member,
  `$1` mixed with `@x`, `:name` versus `::cast` confusion, and unterminated
  string / dollar-quote / comment.
- *Exit:* the existing PostgreSQL integration tests pass through generated code, and the
  differential corpus is clean.

**Phase 2: multi-statement SQL through `NpgsqlBatch`, on emitted bodies.**

Decided (2026-12-05): this is where the internals get rewritten, as **the first consumer of the
emitted-bodies major**, not a repeat of #84's factory approach. In an emitted body the batch is a
few lines (`new NpgsqlBatch`, K commands, typed parameters), and the same body unlocks the rest of
provider-specialization.md (`NpgsqlParameter<T>` with no boxing, a concrete `NpgsqlDataReader`,
prepare). Batching on factories would mean doing it twice.

**Emitted bodies ship behind a toggle**: opt-in at first, with the **stated goal of becoming
opt-out** and then the default. The factory path stays as the fallback while the toggle exists,
so both must stay green on the corpus. Flipping the default needs its own exit criteria, written
down before the opt-in ships, so the flip is a measured decision rather than a drift. As a
minimum: corpus parity with the factory path, no allocation or timing regression on the
agnostic arm, and a release cycle as opt-in. The spelling (a `[module: ...]` attribute, an MSBuild
property, or both) follows the declarative-config position in
[typehandler-registration.md](typehandler-registration.md) ❓.

**Verified (2026-12-05), batch against today's multi-statement command.** The comparison was a
named multi-statement `NpgsqlCommand` (today's path) against an `NpgsqlBatch` with one
positional command per statement. It ran on Npgsql 6.0.13, 8.0.9 and 10.0.2 against
PostgreSQL 17.11. Everything Dapper observes is identical:

- `ExecuteNonQuery` gives the same total. A `SELECT` contributes nothing, and the batch also
  exposes per-command `RecordsAffected` (`[2,1,-1,1]`).
- The reader gives the same result sets in the same order, skipping statements that return no
  rows, with the same `RecordsAffected` total.
- A failure mid-way with no explicit transaction rolls back the earlier statements in both
  cases: both run as one implicit transaction.
- `ExecuteScalar` reads the first row of the first result set in both.
- The one difference is an improvement. On 6.x and 8.x, `PostgresException.BatchCommand`
  names the failing statement on the batch and is empty on the command. On 10.0.2 it is null
  for both.

Still open: multi-exec (`Execute(sql, list)`), where each element contributes K batch commands,
and `QueryMultiple`.

**Direction (2026-12-05): emit the Npgsql arm; don't bend the factory.** The AOT runtime's
command-shaping layer is an implementation detail and may be over-abstracted for this:
`CommandFactory<T>`, `Command<T>`, `UnifiedCommand` and thread-static reuse. Removing
boilerplate in favour of generated code is acceptable. The phase-1 slice already shows the
cost of fitting in: `[CacheCommand]` declines because reuse resets `CommandText`, and the
parameter shape is chosen inside `AddParameters` by a runtime test. So the Npgsql path should
become an emitted arm at the top of the interceptor:
`if (cnn is NpgsqlConnection npgsql) { ... } else { <today's call, unchanged> }`.

- **Inside the arm:**
  - build an `NpgsqlCommand` (one statement) or an `NpgsqlBatch` (several) directly;
  - add typed `NpgsqlParameter<T>` with no names and no boxing;
  - set transaction and timeout;
  - open-if-closed, execute, and read.
- **Testing the connection is fine here.** We create the command ourselves from it, and a
  wrapped connection is not an `NpgsqlConnection`, so it takes the unchanged arm. That is the
  intent of design rule 4.
- **Reuse only what earns it:**
  - the generated `RowFactory<T>` (column tokenizing and binding: the valuable part);
  - type-handler and `DbString` helpers;
  - a small open/close helper, by extracting the logic in `SyncCommandState` /
    `AsyncCommandState`, which today take a `DbCommand`.

  Leave `Command<T>`, `CommandFactory<T>` and `UnifiedCommand` out of the arm.
- **Consequences:**
  - the phase-1 factory slice (#244) becomes a stepping stone. Its rewriter, bound names,
    toggle, goldens and integration harness carry over; the factory `GetCommand` override and
    the `positional ? "" : name` naming are then replaced by the arm;
  - lifting `[CacheCommand]` in factory form is no longer worth doing;
  - numbering can go back to first appearance per statement, because the arm owns parameter
    order.
- **The toggle is unchanged:** the arm is the opt-in emitted-bodies path described above.

**Phase 3: "no runtime rewriting needed" as a checkable property.**

An opt-in build property turns every PostgreSQL call site that cannot be rewritten into a warning
(next free id at time of writing: DAP058). A clean build then means
`Npgsql.EnableSqlRewriting=false` can be set with confidence. This needs a policy for
zero-parameter statements on a plain command: with the switch off they are sent raw, which is
right for one statement; several statements must be split into a batch by us.

**Phase 4: `in @ids` on PostgreSQL works.** See below.

## List parameters (`in @ids`)

Aim, decided 2026-12-05: **plug this gap.** It turns out to be a gap in vanilla's PostgreSQL
story that Dapper.AOT inherits, rather than an AOT oversight. Verified against code:

- **Dapper.AOT delegates enumerable members to vanilla.** The generator emits a call to
  `SqlMapper.PackListParameters` (`DapperInterceptorGenerator.cs`, the `IsExpandable` arm), so
  AOT behaves exactly like vanilla here, including clearing `CanPrepare`;
- **vanilla does not expand lists on Npgsql.** `PackListParameters` checks
  `FeatureSupport.Get(command.Connection).Arrays`, which is true when the connection's type name
  is `NpgsqlConnection` (Dapper `FeatureSupport.cs`, as of `ec9d15a`). The whole list then becomes
  **one array parameter** named `ids`, and the SQL text is left alone;
- **so `where id in @ids` on a plain Npgsql connection becomes `in $1`, which is invalid SQL.**
  PostgreSQL users have to write `= any(@ids)` today. Pinned: `VanillaInListIsInvalidOnNpgsql`
  gets `42601` (syntax error at `$1`);
- **and wrapped connections behave differently.** The check reads the connection's type name and
  does not unwrap, so through MiniProfiler and similar wrappers, `FeatureSupport` returns
  `Default` and the list *is* expanded to `in (@ids1, @ids2, ...)`, which works. The same code is
  valid through a wrapper and invalid without one.

Two consequences, in order:

1. **Enumerable members do not block the positional rewrite (phase 1).** On the guarded Npgsql
   arm the connection is an `NpgsqlConnection`, so vanilla's behaviour is a single array
   parameter. That is a fixed shape, so it can be emitted directly as one positional parameter
   and stays preparable, with no runtime call. This matches vanilla exactly. Outside the guard,
   keep delegating to `PackListParameters`;
2. **then make `in @ids` itself work (phase 4).** Rewrite `in @ids` to `= ANY($n)` and
   `not in @ids` to `<> ALL($n)` on the Npgsql arm. This diverges from vanilla only where vanilla
   fails, and gives one SQL shape whatever the list size, which is a plan-cache win. The
   semantics need pinning by tests, not argument:
   - empty list: `= ANY('{}')` is false and `<> ALL('{}')` is true, matching what vanilla's
     expanded form gives through a wrapper (pinned against PostgreSQL);
   - lists containing null: `x not in (..., null)` and `x <> ALL(array[..., null])` both yield
     null, and `in` / `= ANY` agree too (pinned);
   - the `in @ids unknown` suffix and the `?ids?` pseudo-positional form decline;
   - `Settings.PadListExpansions` and `InListStringSplitCount` do not apply on this arm, because
     vanilla does not reach them on Npgsql either.

   Whether this lands as default or opt-in follows from how vanilla treats it. Vanilla never
   produces working SQL here, so it is on wherever the rewrite is (`dapper.npgsql_rewrite`).

   **Landed** (branch `pgsql/next`, ahead of the phase order, since it was small): both
   consequences. A list member is one unnamed parameter, `Value = AsValue((object?)x)`, which is
   vanilla's `SanitizeParameterValue` for a list. The rewriter takes per-name list flags; a
   list placeholder right after `in` / `not in` (comments aside) is rewritten as above, and
   anywhere else is a plain `$n`. `in @x unknown` declines (`UnsupportedListSyntax`). The
   integration test compares every shape with vanilla's expanded SQL on the same rows.
   Precedence: `IN` binds tighter than comparison operators, so `a = b in @x` now reads as
   `a = b = any($1)`, which is a syntax error; vanilla's `in $1` was one already, so nothing that
   worked changes meaning. Non-constant SQL still declines, so there `in @ids` still fails on
   Npgsql, as with vanilla.

## Progress

**Phase 1, first slice (all of phase 1 so far is one draft tranche, #243, on branch `pgsql/tokenizer`):** the tokenizer and the rewrite as a
pure function, not yet wired into the generator.

- `SqlAnalysis/Lexing/SqlTokenizer.cs`: one lexer, with `SqlDialect` switching the differences.
  `PostgreSql` (the server's lexing, Npgsql's placeholder spellings), `SQLite` and `General` exist; only PostgreSQL has a consumer.
- `SqlAnalysis/Lexing/NpgsqlRewriter.cs`: SQL plus Dapper's bound names gives either statements
  with `$n` text and the bound index behind each `$k`, or a decline reason.
- `NpgsqlRewriterTests`: hand-written cases, each also checked against Npgsql's own
  `SqlQueryParser` by reflection, plus a seeded fuzz corpus of 50k inputs per run. Set
  `DAPPERAOT_FUZZ=iterations[,seed]` for a local soak. Clean against Npgsql 10.0.2 (net8/net10)
  and 8.0.9 (net48); 4M inputs over seeds 1-4 at the time of writing, about 42% compared and the
  rest declined (mostly random fragments leaving quotes open).

**The target is correct lexing; Npgsql is the oracle, not the specification.** An earlier cut of
this branch mirrored Npgsql's parser exactly, including where it is wrong. That was the wrong goal:
failing identically is not equivalence worth having. The position now:

- the tokenizer lexes PostgreSQL as the server does. Npgsql's placeholder *spellings* (`@x`,
  `:x`, names as Npgsql reads them, and a placeholder naming no parameter left as written) are
  kept, because they decide what is rewritten in valid SQL; `a[1:2]` is safe because of the
  last one;
- where Npgsql's parser and the server disagree, the rewriter **declines**
  (`NpgsqlRewriteDecline.NpgsqlMisparse`). It does not emit the correct reading, because a
  wrapped connection still goes through Npgsql's parser, and behaviour must not depend on
  wrapping. Declining keeps today's behaviour, bug included;
- the differential tests therefore treat any divergence as news: our bug, or a new Npgsql one to
  classify. 4M fuzzed inputs (seeds 1-4) find nothing outside the known cases.

**Known Npgsql misparses** (8.0.9 and 10.0.2, confirmed through the harness):

| case | what Npgsql does | does it matter? |
| --- | --- | --- |
| a statement after a top-level `;` starting with `@`, `:`, `$` or `E'` | treats that first character as preceded by itself (its `SemiColon` state leaves `ch` there), so `select 1; @a` is sent as `@a` with nothing bound | no: no valid statement starts that way, so the server rejects it either way |
| a doubled quote inside `E'...'` | ends the escape string at `''` and scans the rest as a plain string. `E'it''s \' @a'` (one literal to the server) is sent as `E'it''s \' $1'` with `a` bound | **yes: valid SQL silently changed.** Confirmed against PostgreSQL 17.11: the server accepts it and an `INSERT` stores `it's ' $1`, where `psql` stores `it's ' @a`; a real placeholder after the literal goes unrewritten. Reported as npgsql#6788, fix proposed as npgsql#6789. Keep declining until a fixed Npgsql is the floor we support |

One thing first suspected as a quirk is not one: straight after a quoted run there is no
"previous character", so `$q$..$q$$t$` opens a second dollar quote. Npgsql and the server agree
on that; it was this branch's first tokenizer that got it wrong.

**Declines at present:** unterminated runs; an unbalanced `)`; native `$1` mixed with rewritten
names; bound names differing only by case; empty statements (`;;`); a plain `'...'` string
containing a backslash (it depends on `standard_conforming_strings`, which only the server
knows); an `E'...'` string with a backslash in any but the clear spellings; and the known Npgsql
misparses above.

**Phase 1, second slice:** the
rewrite wired into the generator, opt-in.

- **Toggle:** the global analyzer option `dapper.npgsql_rewrite = true` (`.globalconfig` /
  `.editorconfig`). It also needs `Npgsql.NpgsqlBatch` to resolve (Npgsql 6+, by symbol). There is no
  MSBuild property yet: the package ships no `CompilerVisibleProperty` props, so that spelling
  waits on the declarative-config decision above.
- **Shape:** a qualifying call-site's factory gets a `PositionalSql` constant. Its `GetCommand`
  calls `base.GetCommand` and then, `if (cmd is NpgsqlCommand)`, swaps in the native text.
  `AddParameters` names each parameter `positional ? "" : "name"` under the same test. One test,
  on the command, decides both; a wrapped connection's command fails it and keeps today's named
  path whole.
- **Deviation from the plan above: numbered in bound order, not first appearance.** `$k` is
  the k-th parameter the factory adds (`NpgsqlRewriter.TryRewriteInBoundOrder`), so
  `AddParameters` keeps its order, and the index-based `UpdateParameters` stays valid. No
  `ParamOrder` is needed, and the rewritten text is the only new key: it joins the interceptor
  group key and the factory key, so sites share a factory only when their rewritten text is
  identical. The cost of bound order: every bound name must be referenced, because a positional
  command sends every parameter it holds. A member Dapper's regex finds only in a comment or
  literal therefore declines (`UnreferencedParameter`).
- **Declines in this slice**, beyond the rewriter's own list:
  - non-`Text` command types;
  - no parameters, or a deferred map;
  - multi-exec (collection args);
  - `[CacheCommand]`: reuse resets `CommandText` to the original;
  - `IncludeLocation`: the `-- path#line` prefix;
  - `GetRowParser`;
  - members included per execution (`Include(...)`);
  - expandable (`in @ids`) and `ICustomQueryParameter` members;
  - non-input directions;
  - more than one statement (phase 2).
- **Tests:**
  - `Interceptors/NpgsqlRewrite.input.cs` golden (option set by a leading `// option: k=v`
    line, which the harness now reads), with rewritten and declined sites side by side. The test
    compilation now references Npgsql, and every existing golden is unchanged by it.
  - `RewritesInBoundOrder` / `DeclinesInBoundOrder`.
  - In the fuzz loop, a bound-order differential: with each `$k` read as the name it binds, the
    text must equal Npgsql's, and Npgsql must send exactly the bound set. A 1M soak (seed 7)
    compared 80k inputs with no divergence.
  - `Dapper.AOT.Test.Integration/NpgsqlRewriteTests`: generated code compiled and run against
    PostgreSQL 15 (Testcontainers). Parameter order differs from SQL order, and an `@id` inside
    a literal survives.

**Third slice: the emitted Npgsql arm.** It replaces the second slice's factory override, per the direction under phase 2. Each
qualifying interceptor starts with
`if (cnn is NpgsqlConnection npgsql && transaction is null or NpgsqlTransaction) return NpgsqlHelpers.X(CommandFactoryN.CreateNpgsql(npgsql, transaction, commandTimeout, param), ...);`,
followed by today's call, unchanged.

- **`CreateNpgsql`:** a static method on the site's command factory, placed there for the
  inherited `AsValue` / `SetValueWithDefaultSize` / `Cast`.
  - It builds one `NpgsqlCommand`, or an `NpgsqlBatch` with one `NpgsqlBatchCommand` per
    statement.
  - `$k` is numbered by first appearance, restarting per statement, as Npgsql numbers it.
  - Each referenced member gets one unnamed `NpgsqlParameter`; a later statement that needs it
    again gets `.Clone()`.
  - A bound member the SQL never references is not added, which is what Npgsql's named path does
    too, so the second slice's `UnreferencedParameter` decline is gone, and so is the bound-order
    mode.
  - Parameter configuration is shared with the named path through `WriteParameterBody`
    (extracted from `WriteArgs`), so values convert identically.
- **`NpgsqlHelpers`:** an in-generation file (`InGeneration/NpgsqlHelpers.cs`), emitted only
  when used.
  - Identical overloads for `NpgsqlCommand` and `NpgsqlBatch`: open-if-closed / execute / read /
    drain / dispose / close.
  - Shapes: `Execute`, `ExecuteScalar` (and `<T>`), `QueryBuffered`, and the first/single
    shapes, each sync and async.
- **Runtime:** reader-level `RowFactory<T>.ReadBuffered[Async]` and sync
  `ReadFirst` / `ReadSingle` (and their `OrDefault` forms), extracted from what `Command<T>`
  does inline. `Command<T>` is not yet refactored onto them.
- **Mirrored on purpose:** the timeout, `CommandTimeout = commandTimeout.GetValueOrDefault()`,
  matches today's named path (#229), so fixing #229 fixes both arms.
- **Now supported:** multi-statement SQL (phase 2's batch, on the arm) and `[CacheCommand]`
  sites (the arm builds its own command; the fallback keeps its cache).
- **Still declines:**
  - non-`Text` command types;
  - no parameters, or a deferred map;
  - multi-exec;
  - `IncludeLocation`;
  - `GetRowParser`;
  - `[CommandProperty]` sites, and a module-level custom `[CommandFactory]`;
  - Type-based (`concreteType`) APIs;
  - unbuffered, or "either", queries;
  - cancellation and `[RowCount]` members;
  - per-execution includes;
  - `in @ids` and custom parameters;
  - output parameters;
  - the rewriter's own declines.
- **Tests:**
  - the `NpgsqlRewrite` golden (rewritten and declined sites side by side, one statement and a
    batch);
  - `RowFactoryReaderTests`;
  - `Dapper.AOT.Test.Integration/NpgsqlRewriteTests` against PostgreSQL 15: one statement, a
    batch with a repeated member, scalar, first-or-default, and async through a batch whose
    first statement returns no rows;
  - the net48 test compilation now also references the `netstandard` and `System.Data.Common`
    facades, which Npgsql 8 (netstandard2.0) needs.

**Fourth slice: typed parameters** (branch `pgsql/next`). An input member with no handler,
not a `DbString`, whose type is a non-nullable `bool` / `short` / `int` / `long` / `float` /
`double` / `decimal` / `Guid` / `DateTime` / `DateTimeOffset` / `TimeSpan`, is built as
`NpgsqlParameter<T>` with `TypedValue` set: no boxing. The `DbType` etc. are set exactly as
before, so Npgsql resolves the same type. Everything else (nullables and reference types, whose
`DBNull` and size handling lives in `AsValue` / `SetValueWithDefaultSize`; enums; handlers) is
unchanged. `.Clone()` of a typed parameter in a batch is covered end to end.

**Cancellation members.** A `CancellationToken` member is not a parameter. The factory gets a
static `GetNpgsqlCancellation(args)` (today's `GetCancellationToken`, without an instance), and
the async arm passes it; an explicit token that can cancel would win, as in today's
`Command<T>`. Checked end to end: a `pg_sleep(10)` is cancelled at 200 ms.

**Unbuffered queries.** `Query(buffered: false)`, `QueryUnbufferedAsync`, and "either" (a
non-constant `buffered`, flagged as neither, emitted as `buffered ? <buffered> : <unbuffered>`, as
`Command<T>.Query` decides). The helpers are iterators that take the args and
`CreateNpgsql` as a static method group (cached delegate), so the command is built and the
connection opened on the first `MoveNext`, as today, not at the call. Async: a consumer's
`WithCancellation` token wins, else the args' own token member, as `Command<T>`. The read loop is
runtime `RowFactory<T>.ReadUnbuffered[Async]`. Checked end to end: an unbuffered
`insert ...; select` has not run before enumeration and has after.

**Multi-exec.** `Execute(sql, list)` / `ExecuteAsync`: the whole list as one `NpgsqlBatch`, each
item adding one batch command per statement via the factory's `AddNpgsql(batch, item)`;
`NpgsqlHelpers.ExecuteMulti[Async]` owns the batch, opens if closed, and returns 0 for an empty or
null list without touching the connection. Only where the target's `DbConnection` has
`CanCreateBatch` (net6+), because that is where today's path also sends one `DbBatch` (so
all-or-nothing is unchanged); elsewhere today runs one command per item, and stays. Detection is
by that member, not the `DbBatch` type, which Npgsql's netstandard2.0 build polyfills (found by
the net48 golden). Declines `[BatchSize]` (sequential or chunked: today's business) and element
token members. Transaction and timeout are applied as in #240; today's batch path ignores both
until #240 lands (#233).

**Async: arrays only.** Today's async multi-exec batches only `TArgs[]`; its `List`,
`IEnumerable`, `ImmutableArray`, `ReadOnlyMemory` and `IAsyncEnumerable` overloads have the batch
call commented out and run one command per item (not all-or-nothing). So the arm takes async
sites only when the cast type is an array; the parity test has an async `List` with a failing
item (today keeps the earlier row; so must we), and fails if the gate is removed. Also: today's
async batch path never opens a closed connection (`InvalidOperationException: Connection is not
open`, verified 2026-12-06; sync opens it), where the arm opens it. Both raised on #240.

Found on the way: today's multi-exec with **several statements per item fails on Npgsql**. It
puts the whole SQL in each `DbBatchCommand`, and Npgsql allows one statement per batch command
(`NotSupportedException`). The rewrite splits them, so it works. Pinned by
`MultiStatementMultiExecFailsOnTodaysPath`, which runs the same user code both ways.

**Parity.** `SameAnswersAsTodaysPath` compiles one user-code file without and then with the
option, on a fresh table each time, and requires identical answers: multi-exec (including a
failing item rolling back its batch), several statements in one call, unbuffered laziness,
single rows and scalars.

**`[RowCount]` members.** Set after the call, as today's `PostProcess` sets them, with the same
number: rows affected for `Execute`; -1 for a scalar; `RecordsAffected` once the reader is
consumed for queries (unbuffered: only after full enumeration); per item for multi-exec, from
that item's own batch commands (summed when it has several statements, -1 if none reported).
Not set when the call fails. The factory gets a static `SetNpgsqlRowCount(args, rowCount)`;
each helper takes an optional `rowCount` callback, so sites without the member are unchanged.
Anonymous args cannot carry the attribute, so they still decline. The parity test covers every
shape, and the answers match today's path.

**Next:**
- `[BatchSize]` multi-exec (chunking, once #240 settles the semantics);
- refactor `Command<T>`'s reads onto the new `RowFactory<T>` helpers;
- the analyzer diagnostics from the tokens, and the SQLite probe.
- **docs (backlog, requested 2026-12-05): a page per key provider.** Each covers core usage; how
  the provider is indicated (a statically known connection type, `[SqlSyntax]`,
  `dapper.sqlsyntax` / `<Dapper_SqlSyntax>`; today all in `docs/sqlsyntax.md`, the natural
  starting point to split); and what is specific to that database. SQL Server: the rich TSQL
  analyzers. PostgreSQL: the native `$n` rewrite and `NpgsqlBatch`, how to enable them
  (`dapper.npgsql_rewrite`), and **real benchmark data** for why it should be preferred:
  throughput and allocations, rewritten versus named, one statement and several.
  `test/UsageBenchmark` already references BenchmarkDotNet, Npgsql and Testcontainers.PostgreSql,
  so the harness exists; numbers come from a real run, not estimates.

## Shared lexer: `Dapper.SqlLexing.Sources` (2026-12-07)

The lexer is also useful at runtime, in vanilla Dapper: `in @ids` expansion runs a
`Regex.Replace` on every execution, and that regex also expands placeholders inside comments and
string literals (changing the data). Decided: share it as a **source-only package hosted here**,
rather than packing Dapper.dll into the analyzer with InternalsVisibleTo (identity clashes in the
.NET Framework VS host, 212 KB of Reflection.Emit to reach 7.5 KB of lexer, internals as a
cross-repo contract) or a submodule.

- `src/Dapper.SqlLexing.Sources/`: `SqlScanner` (the single implementation: a mutable struct,
  `TryNext(out SqlToken)`, no allocation), `SqlTokenizer.Tokenize` (a `List` wrapper, for the
  analyzer's random access), `SqlToken`/`SqlTokenKind`, `SqlDialect`. All `internal`,
  `// <auto-generated/>` plus `#nullable enable`, BCL only, no `System.Collections.Immutable`.
- The analyzer links the files; the project packs them as `contentFiles/cs/any`
  (`buildAction=Compile`), `DevelopmentDependency`, no lib, no dependencies. Built from
  `Build.csproj`, so `release.yml`'s `src/Dapper.*` glob publishes it with the rest; nuget.org
  trusted publishing must allow the new id ❓.
- Proven from a Dapper branch (`sql-lexing`, local, against a locally packed version): compiles
  into all of Dapper and Dapper.StrongName's targets (net461, netstandard2.0, net8.0, net10.0)
  with no warnings, adds no dependency or `.cs` to Dapper's package, and a test there passes on
  net481/net8.0/net10.0. The Dapper PR needs the package on nuget.org first.

**Benchmarks** (scratch BenchmarkDotNet, not committed; 38-char/2-member, 240-char/6-member,
11 KB/24-member adversarial SQL):
- Member detection: the scanner allocates 0 B everywhere and beats vanilla's per-member regex
  everywhere (net10 adversarial 21.6 us vs 62.9 us; net481 51 us vs 977 us). Dapper.AOT's
  `CommandFactory.Include` (IndexOf) is faster still (5.1 us), but cannot see comments or strings.
- `in @ids` expansion: the scanner is correct where the regex is not, and faster except net10
  "typical" (655 ns vs 352 ns): the regex is vectorized, the scanner visits every character.
- `ImmutableArray` to `List` alone cut the tokenizer's allocations by about a quarter.

**Skim (landed):** `new SqlScanner(sql, dialect, skim: true)` jumps to the next character that
can start a non-inert token (`SearchValues` on net8+, `IndexOfAny` down-level), and yields
exactly the full scan's tokens less whitespace, words, numbers and inert symbols (fuzz-tested in
`Dapper.SqlLexing.Test`, which compiles the sources directly so both paths run). With
locals-for-fields in `TryNext`, skim beats vanilla's regex everywhere: member detection net10
18 ns / 105 ns / 10.2 us (regex 167 ns / 838 ns / 64 us), net481 77 ns / 511 ns / 42 us (regex
1.3 us / 14.4 us / 1,026 us), all 0 B; expansion net10 typical 154 ns vs 374 ns. `Include` is
still faster on net10's dense adversarial case (5.2 us) but is blind to comments and strings.

**Grammar (landed):** the token grammar both consumers need, shared by the generator and
Dapper's runtime (see [tokens.md](tokens.md)):
- Dapper's own tokens in every dialect: `PseudoPositionalParameter` (`?name?`) and
  `LiteralToken` (`{=name}`, not after a word character), as Dapper's regexes read them;
  `SqlToken.GetParameterName` / `IsParameterNamed` (no allocation) cover all three named kinds.
- Dialects: `SqlServer` (`@` only, brackets, nested comments, literal backslash), `MySql`
  (backslash escapes in `'` and `"`, both strings; backticks; `#`; `--` only before a space;
  `@name`, `?name`, `?`), `Oracle` (`:name`, `q'[...]'`), and `General` widened to everything
  Dapper recognises (`@ : ? $` prefixes, lone `?`).
- "Cannot vouch": `SqlToken.IsDoubtful` = unterminated (any dialect) or `Ambiguous` (only in
  `General`, via `FlagVendorSyntax`: a backslash in a string, a word-prefixed string other than
  `N`/`X`/`B` such as `E'..'`, `q'..'`, `_utf8'..'`, or a `$$`/`$tag$` opener). Not caught:
  `[it's]` or `` `it's` `` in General (brackets and backticks can't be enabled there without
  hiding PostgreSQL's `data['key']`).
- The `unknown` list hint needs no token: it is the next significant `Word`.
- The Npgsql rewriter declines `?name?` and `{=name}` (`DapperTokens`); before, they were copied
  into the rewritten SQL.
- Skim cost of the extra stops: typical case net10 105 -> 122 ns, net481 511 -> 600 ns; still
  well ahead of the regex.

**Next:** the consumers: the generator's member binding (dialect from SqlSyntax), `{=name}` and
`?foo?`; Dapper's `FilterParameters`, list expansion, `PassByPosition`, literals and legacy
detection, with a regex fallback when a token is doubtful. Members referenced only inside strings
or comments are **not** bound when the lexer vouches (decided 2026-12-07; see tokens.md section 5).

## Stretch goal: query shape from the tokenizer

Beyond rewriting, the tokenizer step could also report **core query-shape features**, enough to
drive some of the validation the T-SQL processor already does (DAP2xx), for dialects that have
none today:

- **parameter names**, as used by each statement: drives unused-parameter (DAP236) and
  placeholder-without-member diagnostics, and is needed by the rewrite anyway;
- **return columns**: the select-list names (`AS` aliases, bare and qualified columns, `*` as
  "unknown") and `RETURNING` lists. This enables `SELECT *` (DAP219), missing or duplicate column
  names (DAP220/DAP221), and potentially checking columns against the row type's members at build
  time;
- **row cardinality when known**: zero, at most one, or many. Examples: `LIMIT 1`, an aggregate
  with no `GROUP BY`, an `INSERT ... VALUES` of one row with `RETURNING`. This enables the
  `First*`/`Single*` checks (the `LIMIT` analogues of DAP229-DAP231), `OFFSET`/`FETCH` literal
  checks (DAP232/DAP233), and the query/no-query expectations that `Query` versus `Execute`
  already imply;
- **statement kind and simple facts**: leading verb (including `WITH ... SELECT`), and `UPDATE` or
  `DELETE` without `WHERE` (DAP223/DAP224).

This is a **shallow recogniser over the token stream, not a grammar**. Tracking parenthesis depth
gets surprisingly far: skipping CTE bodies and subqueries, and taking column names from the first
branch of a `UNION`. Anything past that is reported as unknown. The output must carry a
**reliability flag**, as `SqlParseOutputFlags.Reliable` does for T-SQL, and shape-based
diagnostics fire only when it is set. A wrong warning on valid SQL costs more trust than a missed
one.

A real PostgreSQL analyzer on par with the ScriptDom-based one is a different and much larger
project. It needs a full grammar, and libpg_query is native, so it cannot run inside an analyzer.
None of the above should wait for it.

## Exploration: how much of this is dialect-neutral?

Decided (2026-12-05): **aim to share, and find out how far that gets us.** The tokenizer starts
dialect-parameterised rather than PostgreSQL-only, and the probe below is the first measurement,
not a gate.

PostgreSQL, SQLite, MySQL and "general / unknown" SQL differ in capability and syntax, but there
may be a useful **common core** that lets one tokenizer and recogniser serve several variants.
The `SqlSyntax` enum already distinguishes `General`, `GeneralWithAtParameters`,
`GeneralWithColonParameters`, `PostgreSql`, `MySql`, `Oracle` and `SQLite`, and today all of them
get no analysis at all.

A likely shape: **one tokenizer, parameterised by a dialect descriptor** (a set of lexical
feature flags) rather than a parser per dialect, layered as follows.

**Lexical layer** (mostly shared, differences are switchable):

| feature | PostgreSQL | SQLite | MySQL | T-SQL |
| --- | --- | --- | --- | --- |
| `'...'` with `''` escaping | ✅ | ✅ | ✅ (plus backslash escapes) | ✅ |
| `--` line comments | ✅ | ✅ | ✅ (needs trailing space), plus `#` | ✅ |
| `/* */` comments nest | ✅ | ❌ | ❌ | ✅ |
| identifier quoting | `"x"` | `"x"`, `[x]`, `` `x` `` | `` `x` `` (`"x"` under ANSI_QUOTES) | `"x"`, `[x]` |
| parameter forms | `@x`, `:x` (Npgsql), `$1` | `?`, `?NNN`, `:x`, `@x`, `$x` | `@x`, `?` | `@x` |
| dialect extras | `$tag$` quoting, `E''`, `::` | `$x` with TCL-style suffixes | | `GO` separators |

All of these are ❓ until checked against each dialect's lexical documentation.

**Statement layer:** splitting on top-level `;` is common, with dialect exceptions: PostgreSQL
`BEGIN ATOMIC`, SQLite `CREATE TRIGGER ... BEGIN ... END`, MySQL `DELIMITER` (a client-side
construct, which declines). T-SQL keeps ScriptDom, which stays authoritative there; nothing here
replaces it.

**Shape layer:** the select list, `RETURNING` (PostgreSQL and SQLite 3.35+; MySQL lacks it),
`LIMIT`/`OFFSET` (PostgreSQL, SQLite and MySQL alike, with `FETCH FIRST` also in PostgreSQL), and
`WHERE` presence are broadly shared. That is roughly the set the stretch goal needs.

**"General" means the conservative intersection.** Recognise only what every enabled dialect
agrees on, and treat anything dialect-ambiguous as unknown, so the reliability flag is never set
on a guess.

The question to answer is whether the shared core is big enough to be worth the
parameterisation, or whether the dialect switches end up everywhere. First probe, early in phase
1: run the tokenizer with its PostgreSQL-only features switched off over the SQLite SQL in our
tests and in the Dapper suite, and record what breaks here. If the switches do end up
everywhere, the fallback is a shared lexical core with dialect-specific statement and shape
layers, a partial share rather than none.

## Caveats

- **The speed win is unmeasured.** Parsing is a per-execution cost only for unprepared commands.
  Measure with the two-workload harness from provider-specialization.md, which is still private
  and needs porting before any number is quoted.
- **The acceptance corpus barely tests PostgreSQL.** The Dapper suite is mostly SQL Server, so
  the differential tests and our own integration tests carry the proof, not the corpus.
- **Error positions.** `PostgresException.Position` refers to the text actually sent, which was
  already Npgsql's rewritten text, so this is no worse than today. Worth a line in the docs.

## Decisions (2026-12-05)

- **Emitted bodies:** committed to in phase 2, behind a toggle that starts opt-in, with the
  stated goal of becoming opt-out.
- **Tokenizer:** aim to share across dialects from the start, and measure how far it gets.
- **`in @ids`:** plug the gap. Enumerable members join the positional rewrite in phase 1, and
  `in @ids` → `= ANY($n)` follows in phase 4.

Still open: the toggle's spelling and its opt-out exit criteria; whether phase 4 is default-on.
