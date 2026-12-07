using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Npgsql;
using System;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;
using AotCalls = NpgsqlBenchmark.Aot.Calls;
using RewrittenCalls = NpgsqlBenchmark.AotRewritten.Calls;
using VanillaCalls = NpgsqlBenchmark.Vanilla.Calls;

namespace NpgsqlBenchmark;

/// <summary>
/// The same Dapper calls (see Calls.cs), three ways: vanilla Dapper (the baseline), Dapper.AOT as
/// it is by default (named parameters: Npgsql parses and rewrites the SQL on every execution),
/// and Dapper.AOT with <c>dapper.npgsql_rewrite</c> (native <c>$n</c> SQL, unnamed parameters,
/// and several statements or rows sent as one <see cref="NpgsqlBatch"/>).
/// </summary>
[MemoryDiagnoser, GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory), CategoriesColumn]
public class NpgsqlBenchmarks : IDisposable
{
    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private readonly NpgsqlConnection connection;
    private readonly NpgsqlBenchmark.Vanilla.EmailChange[] vanillaRows = new NpgsqlBenchmark.Vanilla.EmailChange[Rows];
    private readonly NpgsqlBenchmark.Aot.EmailChange[] aotRows = new NpgsqlBenchmark.Aot.EmailChange[Rows];
    private readonly NpgsqlBenchmark.AotRewritten.EmailChange[] rewrittenRows = new NpgsqlBenchmark.AotRewritten.EmailChange[Rows];
    private const int Rows = 10;

    public NpgsqlBenchmarks()
    {
        container.StartAsync().GetAwaiter().GetResult();
        connection = new NpgsqlConnection(container.GetConnectionString());
        connection.Open();
        using var cmd = new NpgsqlCommand("""
            create table rewrite_customers(id int primary key, name text not null, email text, created timestamptz not null default now());
            insert into rewrite_customers(id, name, email) select i, 'name ' || i, 'n' || i || '@example.com' from generate_series(1, 1000) i;
            """, connection);
        cmd.ExecuteNonQuery();
        for (int i = 0; i < Rows; i++)
        {
            vanillaRows[i] = new() { Id = i + 1, Email = "v" + i };
            aotRows[i] = new() { Id = i + 1, Email = "a" + i };
            rewrittenRows[i] = new() { Id = i + 1, Email = "r" + i };
        }
    }

    public void Dispose()
    {
        connection.Dispose();
        container.DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    private int id;
    private int NextId() => id = (id % 1000) + 1;

    [Benchmark(Baseline = true), BenchmarkCategory("Query, one statement")]
    public string? QueryVanilla() => VanillaCalls.Query(connection, NextId())?.Name;

    [Benchmark, BenchmarkCategory("Query, one statement")]
    public string? QueryAot() => AotCalls.Query(connection, NextId())?.Name;

    [Benchmark, BenchmarkCategory("Query, one statement")]
    public string? QueryAotRewritten() => RewrittenCalls.Query(connection, NextId())?.Name;

    [Benchmark(Baseline = true), BenchmarkCategory("Query, one statement, async")]
    public async Task<string?> QueryVanillaAsync() => (await VanillaCalls.QueryAsync(connection, NextId()))?.Name;

    [Benchmark, BenchmarkCategory("Query, one statement, async")]
    public async Task<string?> QueryAotAsync() => (await AotCalls.QueryAsync(connection, NextId()))?.Name;

    [Benchmark, BenchmarkCategory("Query, one statement, async")]
    public async Task<string?> QueryAotRewrittenAsync() => (await RewrittenCalls.QueryAsync(connection, NextId()))?.Name;

    [Benchmark(Baseline = true), BenchmarkCategory("Two statements")]
    public int TwoStatementsVanilla() => VanillaCalls.TwoStatements(connection, NextId());

    [Benchmark, BenchmarkCategory("Two statements")]
    public int TwoStatementsAot() => AotCalls.TwoStatements(connection, NextId());

    [Benchmark, BenchmarkCategory("Two statements")]
    public int TwoStatementsAotRewritten() => RewrittenCalls.TwoStatements(connection, NextId());

    [Benchmark(Baseline = true), BenchmarkCategory("Multi-exec, 10 rows")]
    public int MultiExecVanilla() => VanillaCalls.MultiExec(connection, vanillaRows);

    [Benchmark, BenchmarkCategory("Multi-exec, 10 rows")]
    public int MultiExecAot() => AotCalls.MultiExec(connection, aotRows);

    [Benchmark, BenchmarkCategory("Multi-exec, 10 rows")]
    public int MultiExecAotRewritten() => RewrittenCalls.MultiExec(connection, rewrittenRows);
}
