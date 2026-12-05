using System.Data;
using System.Linq;
using Dapper.AOT.Test.Integration.Executables.Models;

namespace Dapper.AOT.Test.Integration.Executables.UserCode;

[DapperAot]
public class NpgsqlRewriteUsage : IExecutable<NpgsqlRewriteResult>
{
    public NpgsqlRewriteResult Execute(IDbConnection connection)
    {
        // one statement: the SQL mentions id before name, and @id inside a literal
        var inserted = connection.Execute(
            $"insert into {NpgsqlRewriteRow.TableName} (id, name, note) values (@id, @name, 'it''s @id: ' || @name)",
            new { name = "fourth", id = 4 });

        // a repeated placeholder, a cast, and a placeholder-shaped comment
        var row = connection.QuerySingle<NpgsqlRewriteRow>(
            $"select id, name, note from {NpgsqlRewriteRow.TableName} where name = @name and id = @id::int and @id > 0 -- not @name",
            new { id = 4, name = "fourth" });

        // several statements: an NpgsqlBatch, with id needed again in the second statement
        var batchAffected = connection.Execute(
            $"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@id, @name); update {NpgsqlRewriteRow.TableName} set note = 'batched' where id = @id",
            new { id = 5, name = "fifth" });

        var count = connection.ExecuteScalar<int>($"select count(*) from {NpgsqlRewriteRow.TableName} where note is not null and id >= @min", new { min = 0 });
        var missing = connection.QueryFirstOrDefault<NpgsqlRewriteRow>($"select id, name, note from {NpgsqlRewriteRow.TableName} where id = @id", new { id = 99 });

        // async, through a batch whose first statement returns no rows
        var asyncName = connection.QueryFirstAsync<string>(
            $"update {NpgsqlRewriteRow.TableName} set name = upper(name) where id = @id; select name from {NpgsqlRewriteRow.TableName} where id = @id",
            new { id = 5 }).GetAwaiter().GetResult();
        var asyncCount = connection.QueryAsync<int>($"select id from {NpgsqlRewriteRow.TableName} where id between @lo and @hi", new { lo = 1, hi = 10 })
            .GetAwaiter().GetResult().Count();

        return new(inserted, row, batchAffected, count, missing, asyncName, asyncCount);
    }
}
