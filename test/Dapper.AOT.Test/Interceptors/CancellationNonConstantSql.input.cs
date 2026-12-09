using Dapper;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

[module: DapperAot]

public static class Foo
{
    // non-constant SQL: the generator cannot see which parameters the SQL uses,
    // so it emits runtime Include(sql, ...) checks per member
    static async Task SomeCode(DbConnection connection, string sql, int id, string name, CancellationToken cancellation)
    {
        // cancellation member between other members
        _ = await connection.ExecuteAsync(sql, new { id, cancellation, name });

        // cancellation member last
        _ = await connection.ExecuteAsync(sql, new MyArgs { Id = id, Name = name, Cancellation = cancellation });
    }

    public class MyArgs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public CancellationToken Cancellation { get; set; }
    }
}
