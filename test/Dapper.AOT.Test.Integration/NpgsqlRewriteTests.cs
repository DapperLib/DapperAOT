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
    }
}
