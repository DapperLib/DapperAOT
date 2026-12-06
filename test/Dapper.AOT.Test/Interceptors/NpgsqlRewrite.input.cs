// option: dapper.npgsql_rewrite=true
using Dapper;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
[module: DapperAot]

public static class Foo
{
    static async Task OneStatement(DbConnection connection, DbTransaction transaction, int id, string name, CancellationToken cancellationToken)
    {
        // $k by first appearance; parameters are added in that order
        _ = connection.Query<Customer>("select * from customers where name = @name and id = @id", new { id, name });
        _ = await connection.QueryAsync<Customer>("select * from customers where name = @name and id = @id", new { id, name });

        // a repeated placeholder reuses its number; literals, comments, casts and dollar quotes are left alone
        // (an explicit \n, not a raw string: the golden must not depend on the checkout's line endings)
        _ = connection.Execute("update customers set name = @name -- @id in a comment\nwhere (id = :id::int or @id is null) and note <> '@name' and tag <> $$@id$$",
            new { id, name }, transaction, commandTimeout: 30);

        // the single-row and scalar shapes
        _ = connection.QueryFirst<Customer>("select * from customers where id = @id", new { id });
        _ = await connection.QuerySingleOrDefaultAsync<Customer>("select * from customers where id = @id", new { id });
        _ = connection.ExecuteScalar<int>("select count(*) from customers where name = @name", new { name });
        _ = await connection.ExecuteScalarAsync("select max(id) from customers where name = @name", new { name });
        _ = await connection.ExecuteAsync("delete from customers where id = @ID", new { id });

        // a CancellationToken member is not a parameter: it cancels the async call, as today
        _ = await connection.ExecuteAsync("delete from customers where id = @id", new { id, cancellationToken });
        _ = connection.Execute("delete from customers where name = @name", new { name, cancellationToken });
    }

    static async Task Batch(DbConnection connection, int id, string name)
    {
        // several statements: one NpgsqlBatch, $k restarting per statement; a member needed
        // again in a later statement gets a clone of its parameter
        _ = connection.Execute("update a set x = @name where id = @id; delete from b where id = @id", new { id, name });
        _ = await connection.QueryFirstOrDefaultAsync<int>("insert into a (name) values (@name); select id from a where name = @name", new { name });
    }

    [CacheCommand]
    static void Cached(DbConnection connection, int id)
    {
        // the arm builds its own command; the fallback keeps its cache
        _ = connection.Execute("delete from customers where id = @id", new { id });
    }

    static async Task Unbuffered(DbConnection connection, string name, bool buffered)
    {
        // unbuffered: the command is built, and the connection opened, on the first MoveNext
        _ = connection.Query<int>("select id from customers where name = @name", new { name }, buffered: false);
        await foreach (var id in connection.QueryUnbufferedAsync<int>("select id from customers where name = @name", new { name })) { }
        _ = connection.Query<int>("update a set x = 1 where name = @name; select id from a where name = @name", new { name }, buffered: false);

        // "either": the caller's buffered argument decides, as today
        _ = connection.Query<int>("select id from customers where name = @name", new { name }, buffered: buffered);
    }

    static async Task MultiExec(DbConnection connection, System.Collections.Generic.List<Row> rows, int[] ids)
    {
        // multi-exec: one NpgsqlBatch for the whole list where today's path also batches (net6+;
        // the net48 golden keeps today's path), each item adding its statements
        _ = connection.Execute("insert into t (id, big) values (@Id, @Big)", rows);
        _ = await connection.ExecuteAsync("insert into t (id, big) values (@Id, @Big)", rows.ToArray());
        _ = connection.Execute("update t set big = @b where id = @a; delete from u where id = @a", new[] { new { a = 1, b = 2L }, new { a = 3, b = 4L } });

        // async with anything but an array: today runs one command per item, so it stays on today's path
        _ = await connection.ExecuteAsync("insert into t (id, big) values (@Id, @Big)", rows);
    }

    [BatchSize(10)]
    static void MultiExecSized(DbConnection connection, System.Collections.Generic.List<Row> rows)
    {
        // an explicit batch size: chunked (or sequential) on today's path
        _ = connection.Execute("insert into t (id) values (@Id)", rows);
    }

    static void Lists(DbConnection connection, int[] ids, System.Collections.Generic.List<string> names)
    {
        // a list is one array parameter, as Dapper binds it on Npgsql; "in @x" (invalid as
        // "in $1") becomes "= any($1)", and "not in @x" becomes "<> all($1)"
        _ = connection.Query<int>("select id from customers where id in @ids and name not in @names", new { ids, names });
        _ = connection.Query<int>("select id from customers where id = any(@ids)", new { ids });
    }

    static void Typed(DbConnection connection, Row row)
    {
        // values Npgsql writes natively go as NpgsqlParameter<T>, unboxed; nullables, enums and
        // strings are built as the named path builds them
        _ = connection.Execute("insert into t values (@Id, @Big, @Flag, @Amount, @Ratio, @Key, @When, @At, @Span, @Maybe, @Kind, @Name)", row);
    }

    public enum Kind { A, B }

    public class Row
    {
        public int Id { get; set; }
        public long Big { get; set; }
        public bool Flag { get; set; }
        public decimal Amount { get; set; }
        public double Ratio { get; set; }
        public System.Guid Key { get; set; }
        public System.DateTime When { get; set; }
        public System.DateTimeOffset At { get; set; }
        public System.TimeSpan Span { get; set; }
        public int? Maybe { get; set; }
        public Kind Kind { get; set; }
        public string Name { get; set; } = "";
    }

    static async Task RowCounts(DbConnection connection, Counted args, System.Collections.Generic.List<Counted> list)
    {
        // a [RowCount] member is set after the call, as today: rows affected, -1 for a scalar,
        // after the reader is consumed for queries; per item for multi-exec
        _ = connection.Execute("update t set x = 1 where id = @Id", args);
        _ = await connection.ExecuteScalarAsync<int>("select count(*) from t where id = @Id", args);
        _ = connection.Query<int>("update t set x = 1 where id = @Id returning id", args);
        _ = await connection.QueryFirstAsync<int>("update t set x = 1 where id = @Id; select @Id", args);
        _ = connection.Query<int>("delete from t where id = @Id returning id", args, buffered: false);
        _ = connection.Execute("update t set x = 1 where id = @Id", list);
    }

    public class Counted
    {
        public int Id { get; set; }
        [RowCount] public int Rows { get; set; }
    }

    static void Declined(DbConnection connection, int id, int[] ids, string name)
    {
        // Dapper's "unknown" list hint
        _ = connection.Query<int>("select id from customers where id in @ids unknown", new { ids });

        // already native: left as written
        _ = connection.Query<int>("select $1", new { id });

        // E'' is misparsed by Npgsql (npgsql#6788): do not rewrite around it
        _ = connection.Query<string>("select E'it''s' || @name", new { name });

        // stored procedure
        _ = connection.Execute("some_proc", new { id }, commandType: CommandType.StoredProcedure);
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
