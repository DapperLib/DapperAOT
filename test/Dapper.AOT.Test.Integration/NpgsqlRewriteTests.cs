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

        // the generated code really is the native form: numbered in parameter order, literals untouched
        Assert.Contains("values ($2, $1, 'it''s @id: ' || $1)", GeneratedCode);
        Assert.Contains("where name = $2 and id = $1::int and $1 > 0 -- not @name", GeneratedCode);

        Assert.Equal(1, result.Inserted);
        Assert.Equal(4, result.Row.Id);
        Assert.Equal("fourth", result.Row.Name);
        Assert.Equal("it's @id: fourth", result.Row.Note);
    }
}
