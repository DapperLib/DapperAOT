using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper.AOT.Test.Integration.Executables.Models;

namespace Dapper.AOT.Test.Integration.Executables.UserCode;

/// <summary>
/// Shapes today's path handles too, so the same code can run with and without
/// <c>dapper.npgsql_rewrite</c> and must give the same answers.
/// </summary>
[DapperAot]
public class NpgsqlParityUsage : IExecutable<string>
{
    public string Execute(IDbConnection connection)
    {
        const string T = NpgsqlRewriteRow.TableName;
        var results = new List<string>();

        // multi-exec, including a failing item: a batch is all-or-nothing on both paths
        results.Add(connection.Execute($"insert into {T} (id, name) values (@Id, @Name)",
            new List<NpgsqlRewriteRow> { new() { Id = 1, Name = "one" }, new() { Id = 2, Name = "two" } }).ToString());
        // (not several statements per item: today's path puts them all in one DbBatchCommand,
        // which Npgsql rejects; see MultiStatementMultiExecFailsOnTodaysPath)
        results.Add(connection.Execute($"update {T} set note = @note where id = @id",
            new[] { new { id = 1, note = "a" }, new { id = 2, note = "b" } }).ToString());
        results.Add(connection.Execute($"insert into {T} (id, name) values (@Id, @Name)", new NpgsqlRewriteRow[0]).ToString());
        try
        {
            connection.Execute($"insert into {T} (id, name) values (@Id, @Name)",
                new[] { new NpgsqlRewriteRow { Id = 3, Name = "three" }, new NpgsqlRewriteRow { Id = 1, Name = "dup" } });
            results.Add("no error");
        }
        catch (System.Data.Common.DbException ex)
        {
            results.Add(ex.SqlState + ":" + connection.ExecuteScalar<int>($"select count(*) from {T} where id = @id", new { id = 3 }));
        }
        results.Add(connection.ExecuteAsync($"insert into {T} (id, name) values (@Id, @Name)",
            new[] { new NpgsqlRewriteRow { Id = 4, Name = "four" }, new NpgsqlRewriteRow { Id = 5, Name = "five" } }).GetAwaiter().GetResult().ToString());

        // several statements, one call
        results.Add(connection.Execute($"update {T} set note = 'x' where id = @id; delete from {T} where id = @id + 100", new { id = 4 }).ToString());

        // unbuffered: lazy on both paths
        var lazy = connection.Query<int>($"insert into {T} (id, name) values (@id, 'lazy'); select id from {T} where id >= @id", new { id = 6 }, buffered: false);
        results.Add(connection.ExecuteScalar<int>($"select count(*) from {T} where id = @id", new { id = 6 }).ToString());
        results.Add(string.Join(",", lazy));

        // single rows and scalars
        results.Add(connection.QueryFirstOrDefault<string>($"select name from {T} where id = @id", new { id = 99 }) ?? "null");
        results.Add(connection.QuerySingle<string>($"select name || ':' || coalesce(note, '') from {T} where id = @id", new { id = 1 }));
        results.Add(string.Join(",", connection.Query<string>($"select name || ':' || coalesce(note, '') from {T} where id > @min order by id", new { min = 0 })));
        return string.Join("|", results);
    }
}
