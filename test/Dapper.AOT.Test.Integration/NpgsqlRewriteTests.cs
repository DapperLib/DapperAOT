using System;
using System.Collections.Generic;
using System.Data;
using Dapper.AOT.Test.Integration.Executables.Models;
using Dapper.AOT.Test.Integration.Executables.UserCode;
using Dapper.AOT.Test.Integration.Setup;
using Xunit;

namespace Dapper.AOT.Test.Integration;

[Collection(SharedPostgresqlClient.Collection)]
public class NpgsqlRewriteTests : IntegrationTestsBase
{
    public NpgsqlRewriteTests(PostgresqlFixture fixture) : base(fixture)
    {
    }

    protected override void SetupDatabase(IDbConnection dbConnection)
    {
        base.SetupDatabase(dbConnection);

        dbConnection.Execute($"""
            CREATE TABLE IF NOT EXISTS {NpgsqlRewriteRow.TableName}(
                id     integer PRIMARY KEY,
                name   varchar(40),
                note   text
            );

            TRUNCATE {NpgsqlRewriteRow.TableName};
        """);
    }

    [Fact]
    public void RewrittenSqlRunsAgainstPostgreSql()
    {
        var result = ExecuteInterceptedUserCode<NpgsqlRewriteUsage, NpgsqlRewriteResult>(DbConnection,
            new Dictionary<string, string> { ["dapper.npgsql_rewrite"] = "true" });

        // the generated code really takes the Npgsql arm, with native SQL
        Assert.Contains("global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(", GeneratedCode);
        Assert.Contains("\"insert into npgsqlRewriteRow (id, name, note) values ($1, $2, 'it''s @id: ' || $2)\"", GeneratedCode);
        Assert.Contains("\"select id, name, note from npgsqlRewriteRow where name = $1 and id = $2::int and $2 > 0 -- not @name\"", GeneratedCode);
        Assert.Contains("new global::Npgsql.NpgsqlBatchCommand(\"update npgsqlRewriteRow set note = 'batched' where id = $1\")", GeneratedCode);

        Assert.Equal(1, result.Inserted);
        Assert.Equal(4, result.Row.Id);
        Assert.Equal("fourth", result.Row.Name);
        Assert.Equal("it's @id: fourth", result.Row.Note);
        Assert.Equal(2, result.BatchAffected); // insert + update, summed as today
        Assert.Equal(2, result.Count);
        Assert.Null(result.Missing);
        Assert.Equal("FIFTH", result.AsyncName);
        Assert.Equal(2, result.AsyncCount);
        Assert.Contains("new global::Npgsql.NpgsqlParameter<long>()", GeneratedCode);
        Assert.Equal("9000000001|t|12.34|0.5|01234567-89ab-cdef-0123-456789abcdef|01:30:00|t|9000000000", result.Typed);

        // lists: the same rows as the expanded SQL vanilla Dapper sends where it expands
        // (a wrapped connection), including the empty-list forms and null semantics
        Assert.Contains("where id = any($1) order by id", GeneratedCode);
        Assert.Contains("where name <> all($1) order by id", GeneratedCode);
        var t = NpgsqlRewriteRow.TableName;
        DbConnection.Execute($"delete from {t} where id > 5"); // the same rows the lists saw (later code adds more)
        string Ids(string sql) => string.Join(",", DbConnection.Query<int>(sql)); // vanilla, literal SQL
        var expanded = string.Join("|",
            Ids($"select id from {t} where id in (4, 99) order by id"),
            Ids($"select id from {t} where id in (select 1 where 1 = 0) order by id"),
            Ids($"select id from {t} where id not in (select 1 where 1 = 0) order by id"),
            Ids($"select id from {t} where name in ('fourth', null) order by id"),
            Ids($"select id from {t} where name not in ('fourth', null) order by id"),
            Ids($"select id from {t} where id = any(array[5]) order by id"));
        Assert.Equal("4||4,5|4||5", expanded); // and pin what that is
        Assert.Equal(expanded, result.Lists);

        Assert.Contains("GetNpgsqlCancellation(param)", GeneratedCode);
        Assert.Equal("cancelled", result.Cancelled);

        Assert.Contains("NpgsqlHelpers.QueryUnbuffered(npgsql, ", GeneratedCode);
        Assert.Contains("NpgsqlHelpers.QueryUnbufferedAsync(npgsql, ", GeneratedCode);
        Assert.Contains("return buffered ? ", GeneratedCode);
        // not run before enumeration; then the batch's rows; async; and "either", unbuffered
        Assert.Equal("0|6|1|4,5,6|4,5|False", result.Unbuffered);

        Assert.Contains("NpgsqlHelpers.ExecuteMulti(npgsql, ", GeneratedCode);
        Assert.Contains("NpgsqlHelpers.ExecuteMultiAsync(npgsql, ", GeneratedCode);
        // 3 inserted; 2 items x 2 updates; async; empty; a failing item undoes its batch
        Assert.Equal("3|4|1|0|rolled back: 0|TEN:a,ELEVEN:b,twelve:,thirteen:", result.Multi);
    }

    [Fact]
    public void SameAnswersAsTodaysPath()
    {
        // the same user code, compiled without and then with the rewrite, on a fresh table each time
        DbConnection.Execute($"truncate {NpgsqlRewriteRow.TableName}");
        var today = ExecuteInterceptedUserCode<NpgsqlParityUsage, string>(DbConnection);
        Assert.DoesNotContain("NpgsqlHelpers", GeneratedCode);

        DbConnection.Execute($"truncate {NpgsqlRewriteRow.TableName}");
        var rewritten = ExecuteInterceptedUserCode<NpgsqlParityUsage, string>(DbConnection,
            new Dictionary<string, string> { ["dapper.npgsql_rewrite"] = "true" });
        Assert.Contains("NpgsqlHelpers.ExecuteMulti(npgsql, ", GeneratedCode);
        Assert.Contains("NpgsqlHelpers.QueryUnbuffered(npgsql, ", GeneratedCode);
        Assert.Contains("SetNpgsqlRowCount", GeneratedCode);

        Assert.Equal(today, rewritten);
        Assert.Equal("2|2|0|23505:0|2|async list 23505:1|1|0|6|null|one:a|one:a,two:b,four:x,five:,lazy:"
            + "|rc exec 5|rc scalar -1|rc query 3|rc first 2|rc lazy before 0|rc lazy after 1|rc multi 1,0,1", rewritten); // and pin what that is
    }

    [Fact]
    public void MultiStatementMultiExecFailsOnTodaysPath()
    {
        DbConnection.Execute($"truncate {NpgsqlRewriteRow.TableName}; insert into {NpgsqlRewriteRow.TableName} (id, name) values (1, 'one'), (2, 'two')");

        // today: the whole SQL goes in each DbBatchCommand, and Npgsql allows one statement per batch command
        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => ExecuteInterceptedUserCode<NpgsqlMultiStatementMultiExecUsage, int>(DbConnection));
        var inner = Assert.IsType<NotSupportedException>(ex.InnerException);
        Assert.Contains("multiple SQL statements", inner.Message);

        // rewritten: one batch command per statement, per item
        Assert.Equal(4, ExecuteInterceptedUserCode<NpgsqlMultiStatementMultiExecUsage, int>(DbConnection,
            new Dictionary<string, string> { ["dapper.npgsql_rewrite"] = "true" }));
    }

    [Fact]
    public void VanillaInListIsInvalidOnNpgsql()
    {
        // what the rewrite fixes: on a plain NpgsqlConnection, vanilla Dapper binds the list as
        // one array and leaves the SQL alone, so "in @ids" reaches the server as "in $1"
        var ex = Assert.ThrowsAny<Npgsql.PostgresException>(() =>
            DbConnection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id in @ids", new { ids = new[] { 4 } }));
        Assert.Equal("42601", ex.SqlState); // syntax_error
    }
}
