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

        // values Npgsql writes natively go as NpgsqlParameter<T>; they must reach the server intact
        var typed = connection.QuerySingle<string>(
            "select concat_ws('|', @big::bigint + 1, @flag, @amount, @ratio, @key, @span, @maybe is null, @big)",
            new { big = 9_000_000_000L, flag = true, amount = 12.34m, ratio = 0.5d, key = new System.Guid("01234567-89ab-cdef-0123-456789abcdef"), span = System.TimeSpan.FromMinutes(90), maybe = (int?)null });

        // lists: one array parameter; "in @x" as "= any($n)", "not in @x" as "<> all($n)"
        string Ids(System.Collections.Generic.IEnumerable<int> ids) => string.Join(",", ids);
        var lists = string.Join("|",
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id in @ids order by id", new { ids = new[] { 4, 99 } })),
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id in @ids order by id", new { ids = new int[0] })),
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id not in @ids order by id", new { ids = new int[0] })),
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where name in @names order by id", new { names = new System.Collections.Generic.List<string?> { "fourth", null } })),
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where name not in @names order by id", new { names = new System.Collections.Generic.List<string?> { "fourth", null } })),
            Ids(connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id = any(@ids) order by id", new { ids = new[] { 5 } })));

        // a CancellationToken member cancels the async call, as on today's path
        string cancelled;
        using (var cts = new System.Threading.CancellationTokenSource(200))
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                connection.ExecuteAsync("select pg_sleep(@seconds)", new { seconds = 10, cancellationToken = cts.Token }).GetAwaiter().GetResult();
                cancelled = "not cancelled";
            }
            catch (System.OperationCanceledException)
            {
                cancelled = watch.Elapsed.TotalSeconds < 5 ? "cancelled" : "cancelled late";
            }
        }

        // unbuffered: nothing runs until enumerated, as today; then a batch, rows streamed
        var lazy = connection.Query<int>(
            $"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@id, 'lazy'); select id from {NpgsqlRewriteRow.TableName} where id >= @id",
            new { id = 6 }, buffered: false);
        var before = connection.ExecuteScalar<int>($"select count(*) from {NpgsqlRewriteRow.TableName} where id = @id", new { id = 6 });
        var streamed = string.Join(",", lazy);
        var after = connection.ExecuteScalar<int>($"select count(*) from {NpgsqlRewriteRow.TableName} where id = @id", new { id = 6 });

        var asyncIds = new System.Collections.Generic.List<int>();
        var enumerator = ((System.Data.Common.DbConnection)connection).QueryUnbufferedAsync<int>(
            $"select id from {NpgsqlRewriteRow.TableName} where id >= @min order by id", new { min = 4 }).GetAsyncEnumerator();
        try
        {
            while (enumerator.MoveNextAsync().AsTask().GetAwaiter().GetResult()) asyncIds.Add(enumerator.Current);
        }
        finally
        {
            enumerator.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        bool buffered = false; // "either": decided at run time
        var either = connection.Query<int>($"select id from {NpgsqlRewriteRow.TableName} where id <= @max order by id", new { max = 5 }, buffered: buffered);
        var unbuffered = $"{before}|{streamed}|{after}|{string.Join(",", asyncIds)}|{string.Join(",", either)}|{either is System.Collections.Generic.List<int>}";

        // multi-exec: one NpgsqlBatch for the whole list
        var many = connection.Execute($"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@Id, @Name)",
            new System.Collections.Generic.List<NpgsqlRewriteRow> { new() { Id = 10, Name = "ten" }, new() { Id = 11, Name = "eleven" }, new() { Id = 12, Name = "twelve" } });
        var manyStatements = connection.Execute(
            $"update {NpgsqlRewriteRow.TableName} set note = @note where id = @id; update {NpgsqlRewriteRow.TableName} set name = upper(name) where id = @id",
            new[] { new { id = 10, note = "a" }, new { id = 11, note = "b" } });
        var manyAsync = connection.ExecuteAsync($"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@Id, @Name)",
            new[] { new NpgsqlRewriteRow { Id = 13, Name = "thirteen" } }).GetAwaiter().GetResult();
        var none = connection.Execute($"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@Id, @Name)", new NpgsqlRewriteRow[0]);
        string atomic;
        try
        {
            // the second item collides with id 10: nothing from this batch remains
            connection.Execute($"insert into {NpgsqlRewriteRow.TableName} (id, name) values (@Id, @Name)",
                new[] { new NpgsqlRewriteRow { Id = 14, Name = "fourteen" }, new NpgsqlRewriteRow { Id = 10, Name = "dup" } });
            atomic = "no error";
        }
        catch (System.Data.Common.DbException ex) when (ex.SqlState == "23505")
        {
            atomic = "rolled back: " + connection.ExecuteScalar<int>($"select count(*) from {NpgsqlRewriteRow.TableName} where id = @id", new { id = 14 });
        }
        var names = string.Join(",", connection.Query<string>($"select name || ':' || coalesce(note, '') from {NpgsqlRewriteRow.TableName} where id between @lo and @hi order by id", new { lo = 10, hi = 14 }));
        var multi = $"{many}|{manyStatements}|{manyAsync}|{none}|{atomic}|{names}";

        return new(inserted, row, batchAffected, count, missing, asyncName, asyncCount, typed, lists, cancelled, unbuffered, multi);
    }
}
