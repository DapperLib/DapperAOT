// option: dapper.npgsql_rewrite=true
using Dapper;
using System.Data.Common;
using System.Threading.Tasks;
[module: DapperAot]

public static class Foo
{
    static async Task Rewritten(DbConnection connection, int id, string name)
    {
        // placeholders numbered in the order the factory adds parameters, not as written
        _ = await connection.QueryAsync<Customer>("select * from customers where name = @name and id = @id", new { id, name });

        // the same SQL shares the factory; a repeated placeholder reuses its number
        _ = await connection.QueryAsync<Customer>("select * from customers where name = @name and id = @id", new { id, name });
        _ = connection.Execute("update customers set name = @name where id = @id or @id is null", new { id, name });

        // literals, comments, casts and dollar quotes are left alone
        _ = connection.QuerySingle<int>("""
            select count(*) from customers -- @id in a comment
            where name <> '@name' and id = :id::int and note <> $$@id$$
            """, new { id });

        // Npgsql's name rules: case-insensitive
        _ = connection.Execute("delete from customers where id = @ID", new { id });
    }

    static void Declined(DbConnection connection, int id, int[] ids, string name)
    {
        // several statements: phase 2 (batches)
        _ = connection.Execute("update a set x = 1 where id = @id; update b set x = 1 where id = @id", new { id });

        // a list parameter (in @ids): arrays come later
        _ = connection.Query<int>("select id from customers where id in @ids", new { ids });

        // already native: left as written
        _ = connection.Query<int>("select $1", new { id });

        // E'' is misparsed by Npgsql (npgsql#6788): do not rewrite around it
        _ = connection.Query<string>("select E'it''s' || @name", new { name });

        // stored procedure
        _ = connection.Execute("some_proc", new { id }, commandType: System.Data.CommandType.StoredProcedure);
    }

    [CacheCommand]
    static void Cached(DbConnection connection, int id)
    {
        // cached commands are re-pointed at the original text on reuse: not yet
        _ = connection.Execute("delete from customers where id = @id", new { id });
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
