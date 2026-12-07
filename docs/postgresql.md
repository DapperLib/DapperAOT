# PostgreSQL (Npgsql)

Dapper.AOT works with [Npgsql](https://www.npgsql.org/) exactly as Dapper does: the same calls, the same
SQL, the same results. On top of that, it can do at build time something Npgsql otherwise does on every
execution: turn Dapper's named parameters into PostgreSQL's native positional form. This page covers
what that rewrite is, how to turn it on, and what it buys.

## Telling Dapper.AOT it is PostgreSQL

The rewrite below needs nothing more than being turned on: it checks the connection at run time, so it
applies whether your code holds an `NpgsqlConnection`, a `DbConnection` or an `IDbConnection`.

The SQL syntax can still be declared as for any provider (see [SQL Syntax](/sqlsyntax)): a connection that
is statically an `NpgsqlConnection`, `[SqlSyntax(SqlSyntax.PostgreSql)]`, `dapper.sqlsyntax = PostgreSql`,
or `<Dapper_SqlSyntax>PostgreSql</Dapper_SqlSyntax>`.

## The native SQL rewrite (opt-in)

PostgreSQL itself only understands positional parameters: `$1`, `$2` and so on. When you write
`where id = @id`, Npgsql parses your SQL on **every execution** to find `@id` (and `:id`), rewrites the
text to `$1`, and splits the SQL into separate statements if there is more than one.

With the rewrite turned on, Dapper.AOT does that work once, at build time, for each call-site it can:

- the SQL is sent in its native form, `where id = $1`, with unnamed parameters, so Npgsql has nothing
  to parse;
- several statements in one call are sent as one [`NpgsqlBatch`](https://www.npgsql.org/doc/basic-usage.html#batching),
  one batch command per statement;
- multi-exec (`Execute(sql, rows)`) sends the whole list as one `NpgsqlBatch`, as Dapper.AOT already
  does without the rewrite where the connection supports batching;
- `in @ids` becomes `= ANY($1)` (and `not in @ids` becomes `<> ALL($1)`), with the list sent as one
  array parameter. Vanilla Dapper's `in @ids` does not work on Npgsql (Npgsql does not expand lists),
  so this only changes calls that used to fail. One SQL text, whatever the list size, is also kind to
  PostgreSQL's plan cache.

### Turning it on

Add a [global analyzer configuration file](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files#global-analyzerconfig)
to the project, for example `.globalconfig` next to the project file:

```ini
is_global = true
dapper.npgsql_rewrite = true
```

It needs Npgsql 6.0 or later (where batching and raw positional SQL arrived), and changes nothing in a
project that does not reference Npgsql.

### What stays as it was

The rewrite is decided per call-site, and anything it cannot do safely keeps the existing path, with no
change in behaviour. In particular:

- **The connection is checked at run time.** The rewritten code runs only when the connection really is
  an `NpgsqlConnection` (and the transaction, if any, an `NpgsqlTransaction`). A wrapped connection,
  such as a profiler's, keeps the named path, so behaviour never depends on wrapping.
- **SQL the rewrite cannot be sure of is left alone.** PostgreSQL's lexing has corners that depend on
  server settings (a backslash in a plain `'...'` string depends on `standard_conforming_strings`), and
  a few where Npgsql's own parser reads SQL differently from the server. In those cases the call-site
  keeps today's path, rather than send text whose meaning could change.
- **Shapes not covered yet** keep today's path: SQL that is not a constant, stored procedures and other
  non-text commands, `[CommandProperty]` and a custom `[CommandFactory]`, `IncludeLocation`,
  `GetRowParser`, `Type`-based APIs, output parameters, custom (`ICustomQueryParameter`) parameters,
  members included per execution, `in @ids unknown`, `[BatchSize]`, and async multi-exec over anything
  but an array (which is not batched today either).

### Performance

The same Dapper calls, compiled three ways: vanilla Dapper, Dapper.AOT, and Dapper.AOT with the rewrite.
PostgreSQL runs in a container on the same machine, so every call includes a real round trip.
The harness is [`test/NpgsqlBenchmark`](https://github.com/DapperLib/DapperAOT/tree/main/test/NpgsqlBenchmark).

| Call | | Mean | Allocated |
| --- | --- | ---: | ---: |
| Query, one statement | vanilla Dapper | 548 µs | 1,152 B |
| | Dapper.AOT | 544 µs | 1,016 B |
| | Dapper.AOT, rewrite | 547 µs | **696 B** |
| Query, one statement, async | vanilla Dapper | 568 µs | 2,472 B |
| | Dapper.AOT | 570 µs | 2,530 B |
| | Dapper.AOT, rewrite | 566 µs | **1,844 B** |
| Two statements in one call | vanilla Dapper | 601 µs | 1,231 B |
| | Dapper.AOT | 599 µs | 1,142 B |
| | Dapper.AOT, rewrite | 598 µs | 1,447 B |
| Multi-exec, 10 rows | vanilla Dapper | 5,484 µs | 6,120 B |
| | Dapper.AOT | **854 µs** | 9,480 B |
| | Dapper.AOT, rewrite | **859 µs** | 6,680 B |

How to read it:

- **Time is the round trip.** Against a local server, each call is dominated by the network and the
  server's work, and all three are within noise of each other for single calls. The client-side parse the
  rewrite saves is microseconds; it shows up as CPU, not as latency.
- **Allocations are where the rewrite shows.** One statement allocates about 30% less than Dapper.AOT
  without the rewrite, and 40% less than vanilla Dapper.
- **Several statements cost a little more.** PostgreSQL's positional form allows one statement per
  command, so two statements go as an `NpgsqlBatch` of two batch commands, which allocates more than
  Npgsql's own internal split of one command (about 300 B here). The server work is unchanged.
- **Multi-exec is about batching.** Dapper.AOT sends the rows as one batch with or without the rewrite,
  where vanilla Dapper makes one round trip per row: here about 6.4 times faster for 10 rows. The rewrite
  brings the allocations back in line with vanilla's.

## Analysis

The SQL Server analyzers (the `DAP2xx` rules) do not apply to PostgreSQL. Dapper's general usage
guidance (parameter and column mapping, API usage) applies as for any provider.
