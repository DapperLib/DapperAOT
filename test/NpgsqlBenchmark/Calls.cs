// The Dapper calls being measured, compiled three times from this one file: by NpgsqlBenchmark
// (vanilla: the generator is not referenced), by NpgsqlBenchmark.Aot (Dapper.AOT, today's
// named parameters) and by NpgsqlBenchmark.AotRewritten (Dapper.AOT with dapper.npgsql_rewrite).
using Dapper;
using Npgsql;
using System;
using System.Threading.Tasks;

#if !VANILLA
[module: DapperAot]
#endif

#if VANILLA
namespace NpgsqlBenchmark.Vanilla;
#elif REWRITTEN
namespace NpgsqlBenchmark.AotRewritten;
#else
namespace NpgsqlBenchmark.Aot;
#endif

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public DateTime Created { get; set; }
}

public sealed class EmailChange
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
}

public static class Calls
{
    // long enough to be realistic: the parse cost scales with the SQL length
    private const string Select = """
        select id, name, email, created
        from rewrite_customers
        where id = @id and name <> @name -- not a @placeholder
        """;

    public static Customer? Query(NpgsqlConnection connection, int id)
        => connection.QuerySingleOrDefault<Customer>(Select, new { id, name = "x" });

    public static Task<Customer?> QueryAsync(NpgsqlConnection connection, int id)
        => connection.QuerySingleOrDefaultAsync<Customer>(Select, new { id, name = "x" });

    // two statements in one command: Npgsql splits them; the rewrite sends one NpgsqlBatch
    public static int TwoStatements(NpgsqlConnection connection, int id)
        => connection.Execute(
            "update rewrite_customers set email = @email where id = @id; update rewrite_customers set name = name where id = @id",
            new { id, email = "e" + id });

    // one statement, many rows: vanilla executes once per row; the rewrite sends one NpgsqlBatch
    public static int MultiExec(NpgsqlConnection connection, EmailChange[] rows)
        => connection.Execute("update rewrite_customers set email = @Email where id = @Id", rows);
}
