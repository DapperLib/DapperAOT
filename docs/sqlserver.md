# SQL Server

Dapper.AOT works with SQL Server through either `Microsoft.Data.SqlClient` or `System.Data.SqlClient`,
exactly as Dapper does. SQL Server is also where Dapper.AOT's usage guidance goes deepest: when it knows
the SQL is T-SQL, it parses each command and checks it.

## How Dapper.AOT knows it is talking to SQL Server

As for any provider (see [SQL Syntax](/sqlsyntax)), in order:

1. the connection is statically a `SqlConnection` (rather than `DbConnection` or `IDbConnection`);
2. `[SqlSyntax(SqlSyntax.SqlServer)]` is in scope;
3. `dapper.sqlsyntax = SqlServer` is set in an analyzer configuration file;
4. `<Dapper_SqlSyntax>SqlServer</Dapper_SqlSyntax>` is set in the project file.

## T-SQL analysis

With the syntax known, constant SQL is parsed as T-SQL, and the `DAP2xx` rules report what they find
alongside your C#: parse errors, and patterns that are legal but probably not what you meant. A few
examples:

- [DAP203](/rules/DAP203): `@@identity`, which is affected by triggers; prefer `SCOPE_IDENTITY()` or `OUTPUT`;
- [DAP223](/rules/DAP223) / [DAP224](/rules/DAP224): `DELETE` or `UPDATE` without a `WHERE`;
- [DAP219](/rules/DAP219): `SELECT *`, where the columns are better named;
- [DAP229](/rules/DAP229) / [DAP230](/rules/DAP230): a `TOP` that disagrees with `QueryFirst` / `QuerySingle`;
- [DAP236](/rules/DAP236): a parameter the SQL never uses;
- [DAP214](/rules/DAP214): a variable that is neither declared nor a parameter.

Each diagnostic links to its own page, and each can be configured or suppressed like any other analyzer
diagnostic.

## Bulk copy

For loading many rows with `SqlBulkCopy`, see [Bulk Copy](/bulkcopy).
