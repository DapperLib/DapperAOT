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
- **list expansion (`in @ids`)**. The idiomatic PostgreSQL form is `= ANY($n)` with an array
  parameter: one SQL shape instead of one per list size, which is a real plan-cache win. But it
  changes the SQL vanilla sends, so it is a separate, opt-in step (phase 4) ❓ (in scope at all?
  undecided);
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
- The cheap analyzer diagnostics come out of the same tokenizer: placeholder with no member,
  `$1` mixed with `@x`, `:name` versus `::cast` confusion, and unterminated
  string / dollar-quote / comment.
- *Exit:* the existing PostgreSQL integration tests pass through generated code, and the
  differential corpus is clean.

**Phase 2: multi-statement SQL through `NpgsqlBatch`.**

This is where the internals get rewritten. The recommendation is to make it **the first
consumer of the emitted-bodies major** rather than repeat #84's factory approach. In an emitted
body the batch is a few lines (`new NpgsqlBatch`, K commands, typed parameters), and the same
body unlocks the rest of provider-specialization.md (`NpgsqlParameter<T>` with no boxing, a
concrete `NpgsqlDataReader`, prepare). Batching on factories means doing it twice ❓ (decision
pending).

To verify, not assume:

- `RecordsAffected` totals for `Execute`, compared with today's multi-statement behaviour;
- result-set order for `Query` (first result set), and later `QueryMultiple`, which maps
  naturally onto batch commands;
- multi-exec (`Execute(sql, list)`), where each element contributes K batch commands;
- `PostgresException.BatchCommand` now being populated: an observable improvement, worth
  documenting.

**Phase 3: "no runtime rewriting needed" as a checkable property.**

An opt-in build property turns every PostgreSQL call site that cannot be rewritten into a warning
(next free id at time of writing: DAP058). A clean build then means
`Npgsql.EnableSqlRewriting=false` can be set with confidence. This needs a policy for
zero-parameter statements on a plain command: with the switch off they are sent raw, which is
right for one statement; several statements must be split into a batch by us.

**Phase 4 (optional, opt-in): `in @ids` becomes `= ANY($n)`.**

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

PostgreSQL, SQLite, MySQL and "general / unknown" SQL differ in capability and syntax, but there
may be a useful **common core** that lets one tokenizer and recogniser serve several variants.
The `SqlSyntax` enum already distinguishes `General`, `GeneralWithAtParameters`,
`GeneralWithColonParameters`, `PostgreSql`, `MySql`, `Oracle` and `SQLite`, and today all of them
get no analysis at all. Worth exploring before phase 1 hardens the tokenizer into
PostgreSQL-only code.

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
parameterisation, or whether the dialect switches end up everywhere. A cheap probe before
committing: run the PostgreSQL tokenizer, with its PostgreSQL-only features switched off, over
the SQLite SQL in our tests and in the Dapper suite, and see what breaks.

## Caveats

- **The speed win is unmeasured.** Parsing is a per-execution cost only for unprepared commands.
  Measure with the two-workload harness from provider-specialization.md, which is still private
  and needs porting before any number is quoted.
- **The acceptance corpus barely tests PostgreSQL.** The Dapper suite is mostly SQL Server, so
  the differential tests and our own integration tests carry the proof, not the corpus.
- **Error positions.** `PostgresException.Position` refers to the text actually sent, which was
  already Npgsql's rewritten text, so this is no worse than today. Worth a line in the docs.

## Open decisions

- Is phase 2 where the emitted-bodies major is committed to, or does batching go onto the factory
  shape first?
- Is `in @ids` to `= ANY($n)` in scope at all, given that it changes the SQL vanilla sends?
- Does the tokenizer start dialect-parameterised, or PostgreSQL-only with generalisation later?
  The probe above should decide.
