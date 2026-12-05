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
    }
}
