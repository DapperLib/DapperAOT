using System.Data;
using Dapper.AOT.Test.Integration.Executables.Models;

namespace Dapper.AOT.Test.Integration.Executables.UserCode;

[DapperAot]
public class NpgsqlRewriteUsage : IExecutable<NpgsqlRewriteResult>
{
    public NpgsqlRewriteResult Execute(IDbConnection connection)
    {
        // parameters are added name-then-id, but the SQL mentions id first (and @id inside a literal)
        var inserted = connection.Execute(
            $"insert into {NpgsqlRewriteRow.TableName} (id, name, note) values (@id, @name, 'it''s @id: ' || @name)",
            new { name = "fourth", id = 4 });

        // a repeated placeholder, a cast, and a placeholder-shaped comment
        var row = connection.QuerySingle<NpgsqlRewriteRow>(
            $"select id, name, note from {NpgsqlRewriteRow.TableName} where name = @name and id = @id::int and @id > 0 -- not @name",
            new { id = 4, name = "fourth" });

        return new(inserted, row);
    }
}
