# Special string-token handling

Dapper rewrites the command text and/or parameter set in several documented-but-obscure ways.
Every one of these is observable behavior that real code depends on; each needs an explicit
AOT position: **replicate**, **replicate with constraints**, or **refuse loudly** (analyzer
error, never silent divergence).

The contract here is **observable behavior only**: the SQL text and parameter set that reach
the provider. The regexes and rewrite internals cited below (from `Dapper/Dapper/SqlMapper.cs`
— `PackListParameters`, `GetInListRegex`, `GetLiteralTokens`, `SanitizeParameterValue`, the
pseudo-positional rewrite — line refs as of `72a54c4`) are *evidence* of that behavior, not
something to replicate structurally. AOT is free to implement all of this however it likes.

## 1. Parameter prefixes

Dapper matches parameters in SQL with any of the prefixes `@`, `:`, `$`, `?` (regex class
`[?@:$]`). AOT's SQL analysis is TSQL-centric; the non-`@` prefixes matter for Postgres /
Oracle / MySQL / OleDb corpora.

## 2. List expansion (`in @ids`)

When a parameter member's value is an `IEnumerable` (and not string/byte[]/special-cased),
Dapper rewrites the SQL and explodes the parameter:

- token grammar: `([?@:$]ids)(?!\w)` with an optional trailing `unknown` keyword (regex in
  `GetInListRegex`, ~`SqlMapper.cs:2150`); there is also a *positional* variant `?ids?` for
  pseudo-positional providers;
- non-empty list → `(@ids1, @ids2, ...)`, one `DbParameter` each; note the SQL text mutates
  **per list size**, which is exactly why the plan-cache-pollution features below exist;
- empty list → a always-false/no-row construct (plus provider-aware null semantics via
  `FeatureSupport`) rather than invalid `()` syntax;
- `Settings.PadListExpansions` → repeat the last value to round the count up, reducing
  distinct SQL shapes;
- `Settings.InListStringSplitCount` (SQL Server, string-typed lists ≥ N) → rewrites to
  `(select cast([value] as <type>) from string_split(@ids, ','))` with a *single* joined
  parameter (~`SqlMapper.cs:2349`);
- the `... in @ids unknown` suffix opts a single expansion out of smart handling.

**AOT today: nothing.** No trace in the generator or runtime library.

**AOT design note:** the *detection* is static (member type is enumerable, token appears in
SQL — the analyzer already sees both), but the *rewrite* is inherently per-invocation (list
size). So generated code needs a runtime helper that takes (sql, values) and produces the
rewritten text + parameters — an AOT-friendly library routine, not codegen per size. The
`string_split` path is a per-provider decision the generator can bake in when the syntax is
known.

## 3. Literal injection (`{=name}`)

`{=name}` (regex `(?<![\p{L}\p{N}_])\{=([\p{L}\p{N}_]+)\}`) is replaced with the **value of
the named member rendered as a SQL literal**, not a parameter. Rules (from
`SanitizeParameterValue` / `Format`):

- bool → `1` / `0`;
- enums → underlying numeric value;
- numerics → culture-invariant text;
- only value types that cannot carry injection are permitted — strings are **not** literal-injectable;
- `DynamicParameters.ReplaceLiterals` exposes the same machinery for custom parameter objects.

Primary use cases: constants the query optimizer should see (e.g. `where Type = {=Active}`),
and providers/positions where parameters are not allowed.

**Generator (branch `aot/literals`, 2026-12-07):** tokens found with the shared lexer
(`SqlLiteralTokens.Find`: not inside strings or comments; on a doubtful token, every pattern
match, as vanilla). Constant SQL is split at build time into a `LiteralPlan` (part of the factory
identity) and the factory's `AddParameters`/`UpdateParameters` write
`cmd.CommandText = string.Concat(seg0, value0, ...)`: bool `? "1" : "0"`, numerics
`ToString(InvariantCulture)`, anything else `SqlMapper.Format` (so enums, nullables, lists and
the string rejection are vanilla's own). SQL known only at run time: the factory calls
`CommandFactory.InjectLiterals` (Dapper.AOT links the shared lexer), with a generated
name-to-text lambda over the members `Format` could accept. A token naming no member stays as
written. Multi-exec writes each row's own text (vanilla reuses the first row's); the run-time
path inherits vanilla's behaviour there, since it reads back `CommandText`.
The run-time check is per call, so it is a single inlined `SqlLiteralTokens.MayContain` scan
(search for `{`, then check for `=`; spans down-level via `SQLLEXING_SPANS`). Measured on 1k of
SQL with no token: 13ns on net10 (was 37ns) and 35ns on net481 (was 225ns).

**AOT today:** the SQL analyzer recognizes the token (it substitutes `@name` before parsing,
`TSqlProcessor.cs:42`), and `Dapper.AOT/Internal/CompiledRegex.cs` carries the same regex —
but nothing in the runtime library or generated code appears to consume it. Assume ❌ until a
fixture proves otherwise. This one is a *good* AOT candidate: when the member value is known
at the call site the rendering rules are all compile-time decidable, and even when not, the
per-type formatting can be emitted statically.

## 4. Pseudo-positional parameters (`?foo?`)

For providers with positional-only parameters (OleDb / Access / some ODBC):

- `?foo?` tokens naming a parameter (ordinal) are rewritten to bare `?`, and the parameters
  become exactly those, in textual order; any other parameter is dropped, a `?foo?` naming no
  parameter is left as written, and **any name used twice throws** (`SqlMapper.cs:1918`);
- `Settings.UseIncrementalPseudoPositionalParameterNames` controls whether the synthesized
  parameters get distinct incremental names;
- interacts with list expansion (the `byPosition` arm of `GetInListRegex`).

**AOT (branch `aot/pseudo-positional`):** constant SQL is rewritten at build time
(`LiteralPlan.Positional`): the factory writes the `?` text and adds the parameters in textual
order, named from vanilla's incremental setting, read at run time; Update and PostProcess
follow the same order, so multi-exec and command caching work. Left on vanilla (silent skip):
a repeated name (vanilla throws), a list or custom member referenced by position (vanilla's
expansion renames by position), a named `@x` member reference mixed in (vanilla drops it), or
SQL the lexer cannot vouch for that the pattern would match. SQL known only at run time:
`CommandFactory.PassByPosition` after the parameters (lexer-based, pattern fallback on doubt),
single-exec only: multi-exec updates parameters by the names the SQL used, which the first row
removed. Better than vanilla: a `?foo?` inside a string or comment is not a token (vanilla
counts it, so `?a? + '?a?'` throws there). Checked end to end over ODBC (SQL Server), AOT
against vanilla.

## 5. Parameter filtering / legacy tokens

For anonymous-type parameters, Dapper only binds members that are actually referenced in the
SQL (regex test per member, ~`SqlMapper.cs:2416`) — *unless* legacy tokens are present
(`Settings.SupportLegacyParameterTokens`, `CompiledRegex.LegacyParameter`). Consequence: an
anonymous object can carry extra members without breaking strict providers.

**AOT today:** filters like vanilla, with a similar regex (`SqlTools.GetParameters`, used from
`DapperAnalyzer.SharedGetParametersToInclude`), so it over-includes in the same places: a member
whose name appears only in a string or comment (`'say hi to @tony'`, `-- @ben`) is bound. DAP236
("is not used, but will be included") fires when the T-SQL parser sees exactly that. It is not a
divergence from vanilla.

**Decision (2026-12-07):** with the shared lexer, a member referenced only inside a string literal
or comment is **not** bound, in the generator and in Dapper's runtime: that is a false positive,
and dropping it is a correctness fix. Only when the lexer vouches for the SQL (no
`SqlToken.IsDoubtful` token); otherwise keep the regex's over-inclusion. DAP236's message changes
to match ("only mentioned in a comment or string literal, so is not bound"), for every dialect.

**Generator (branch `aot/lexer-binding`):** `SqlTools.GetParameters(sql, syntax, ...)` binds on
the scanner (skim), dialect from `[SqlSyntax]` or the connection type (`GetBindingSyntax`,
shared by analyzer and generator so both bind the same members), falling back to the regex
when a token is doubtful. Caveat: the `dapper.sqlsyntax` option is not used for binding, since
the generator's per-call step does not see options; a `DbConnection` call binds as General.
`?x?` names count as references (as vanilla's filter regex matches them). DAP236 now only
fires where the T-SQL analysis disagrees with the lexer (e.g. a General `$action`), or on fallback.

## 6. Stored-proc name detection

Dapper and AOT both infer text-vs-proc when `commandType` is unspecified
(`WhitespaceOrReserved` heuristic — shared regex, `DapperAotExtensions.cs:59`). Believed
equivalent; pin with a corpus test.

## Runtime-provided SQL (Marc's question, 2026-08-18)

The member set is always known at build time even when the SQL is not; only each member's
*role* varies (bind / inject / expand / unused). Three-tier emission:

1. constant SQL with tokens → fully baked injection/expansion code, zero runtime decision;
2. constant SQL without tokens → today's code, zero overhead;
3. runtime SQL → keep the statically-typed per-member code for each possible role, gated by
   a runtime role-assignment scan of the SQL, **memoized per call-site factory** with a
   single-slot cache (`ReferenceEquals` then string equality) - the dominant "runtime"
   string is built once and reused, so the steady state is one reference compare.

Precedent: deferred-map call-sites already emit runtime `Include(sql, commandType, name)`
tests - runtime SQL interrogation is an existing pattern here, extended not invented. Never
worse than vanilla (which runtime-scans too, cached per Identity in a global dictionary;
per-composed-call SQL misses that cache as well). Cost named honestly: tier-3 factories
carry both role implementations for members that *could* be literal (value-typed) or
expandable (enumerable), so runtime-SQL call-sites get fatter factories; members that can
never play those roles pay nothing.

## Decision table (to fill in as designs land)

| token | AOT position | design sketch |
| --- | --- | --- |
| list expansion | replicate | runtime helper; analyzer already detects the shape |
| `string_split` optimization | replicate (per-syntax) | generator bakes in when provider known |
| pad expansions | replicate | same helper, setting/attr |
| `{=literal}` | replicate | compile-time formatting where possible |
| `?foo?` pseudo-positional | replicate | static rewrite when SQL is literal |
| param filtering | tbd | parity vs "include + warn" — currently diverges |
| `unknown` suffix | tbd | rare; refuse-loudly may be acceptable |
