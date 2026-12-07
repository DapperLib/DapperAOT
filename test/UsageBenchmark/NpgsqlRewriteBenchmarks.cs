using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;

namespace Dapper;

/// <summary>
/// What <c>dapper.npgsql_rewrite</c> changes, isolated: the same ADO.NET calls the generated code
/// makes, with only the SQL and parameter style differing.
/// <list type="bullet">
/// <item><b>Named</b>: <c>@name</c> SQL and named parameters, as Dapper.AOT emits by default;
/// Npgsql parses and rewrites the SQL on every execution, and splits several statements.</item>
/// <item><b>Rewritten</b>: native <c>$n</c> SQL and unnamed parameters, as the rewrite emits;
/// Npgsql sends it as-is, and several statements go as one <see cref="NpgsqlBatch"/>.</item>
/// </list>
/// </summary>
[MemoryDiagnoser, GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory), CategoriesColumn]
public class NpgsqlRewriteBenchmarks : IDisposable
{
    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private readonly NpgsqlConnection connection;

    // long enough to be realistic: the parse cost scales with the SQL length
    private const string SelectNamed = """
        select id, name, email, created
        from rewrite_customers
        where id = @id and name <> @name -- not a @placeholder
        """;
    private const string SelectRewritten = """
        select id, name, email, created
        from rewrite_customers
        where id = $1 and name <> $2 -- not a @placeholder
        """;
    private const string BatchNamed = "update rewrite_customers set email = @email where id = @id; select id, name, email, created from rewrite_customers where id = @id";
    private const string BatchRewritten0 = "update rewrite_customers set email = $1 where id = $2";
    private const string BatchRewritten1 = "select id, name, email, created from rewrite_customers where id = $1";

    public NpgsqlRewriteBenchmarks()
    {
        container.StartAsync().GetAwaiter().GetResult();
        connection = new NpgsqlConnection(container.GetConnectionString());
        connection.Open();
        using var cmd = new NpgsqlCommand("""
            create table rewrite_customers(id int primary key, name text not null, email text, created timestamptz not null default now());
            insert into rewrite_customers(id, name, email) select i, 'name ' || i, 'n' || i || '@example.com' from generate_series(1, 1000) i;
            """, connection);
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        connection.Dispose();
        container.DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    private int id;
    private int NextId() => id = (id % 1000) + 1;

    private static int ReadRow(NpgsqlDataReader reader)
    {
        int total = 0;
        do
        {
            while (reader.Read()) total += reader.GetInt32(0) + reader.GetString(1).Length;
        } while (reader.NextResult());
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Query, one statement")]
    public int QueryNamed()
    {
        using var cmd = new NpgsqlCommand(SelectNamed, connection);
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = NextId() });
        cmd.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = "x" });
        using var reader = cmd.ExecuteReader();
        return ReadRow(reader);
    }

    [Benchmark, BenchmarkCategory("Query, one statement")]
    public int QueryRewritten()
    {
        using var cmd = new NpgsqlCommand(SelectRewritten, connection);
        cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = NextId() });
        cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = "x" });
        using var reader = cmd.ExecuteReader();
        return ReadRow(reader);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Query, one statement, async")]
    public async Task<int> QueryNamedAsync()
    {
        await using var cmd = new NpgsqlCommand(SelectNamed, connection);
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = NextId() });
        cmd.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = "x" });
        await using var reader = await cmd.ExecuteReaderAsync();
        return ReadRow(reader);
    }

    [Benchmark, BenchmarkCategory("Query, one statement, async")]
    public async Task<int> QueryRewrittenAsync()
    {
        await using var cmd = new NpgsqlCommand(SelectRewritten, connection);
        cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = NextId() });
        cmd.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = "x" });
        await using var reader = await cmd.ExecuteReaderAsync();
        return ReadRow(reader);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Two statements")]
    public int TwoStatementsNamed()
    {
        using var cmd = new NpgsqlCommand(BatchNamed, connection);
        int key = NextId();
        cmd.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = "e" + key });
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = key });
        using var reader = cmd.ExecuteReader();
        return ReadRow(reader);
    }

    [Benchmark, BenchmarkCategory("Two statements")]
    public int TwoStatementsRewritten()
    {
        using var batch = new NpgsqlBatch(connection);
        int key = NextId();
        var email = new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = "e" + key };
        var idArg = new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Integer, Value = key };
        var cmd = new NpgsqlBatchCommand(BatchRewritten0);
        cmd.Parameters.Add(email);
        cmd.Parameters.Add(idArg);
        batch.BatchCommands.Add(cmd);
        cmd = new NpgsqlBatchCommand(BatchRewritten1);
        cmd.Parameters.Add(idArg.Clone());
        batch.BatchCommands.Add(cmd);
        using var reader = batch.ExecuteReader();
        return ReadRow(reader);
    }
}
