using BenchmarkDotNet.Running;

// `dotnet run -c Release`; Docker must be running (the database is a Testcontainers PostgreSQL).
// Pass `--verify` to run each call once, three ways, and print what came back, without benchmarking.
if (args is ["--verify"])
{
    using var b = new NpgsqlBenchmark.NpgsqlBenchmarks();
    System.Console.WriteLine($"query: {b.QueryVanilla()} / {b.QueryAot()} / {b.QueryAotRewritten()}");
    System.Console.WriteLine($"query async: {await b.QueryVanillaAsync()} / {await b.QueryAotAsync()} / {await b.QueryAotRewrittenAsync()}");
    System.Console.WriteLine($"two statements: {b.TwoStatementsVanilla()} / {b.TwoStatementsAot()} / {b.TwoStatementsAotRewritten()}");
    System.Console.WriteLine($"multi-exec: {b.MultiExecVanilla()} / {b.MultiExecAot()} / {b.MultiExecAotRewritten()}");
    return;
}
BenchmarkSwitcher.FromAssembly(typeof(NpgsqlBenchmark.NpgsqlBenchmarks).Assembly).Run(args);
