using Dapper.AOT.Test.TestCommon;
using Dapper.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Dapper.AOT.Test;

/// <summary>
/// <c>dapper.npgsql_rewrite</c> only takes effect when Npgsql (6+, for <c>NpgsqlBatch</c>) is
/// referenced: the generated arm names <c>NpgsqlConnection</c> etc, so without it the option
/// must change nothing.
/// </summary>
public class NpgsqlRewriteOptInTests
{
    private const string Source = """
        using Dapper;
        using System.Collections.Generic;
        using System.Data.Common;
        [module: DapperAot]

        public static class Foo
        {
            static void Sites(DbConnection connection, int id, int[] ids, List<Row> rows)
            {
                _ = connection.Execute("update t set x = 1 where id = @id", new { id });
                _ = connection.Query<int>("select id from t where id in @ids", new { ids });
                _ = connection.Query<int>("update t set x = 1 where id = @id; select @id", new { id }, buffered: false);
                _ = connection.Execute("insert into t (id) values (@Id)", rows);
            }

            public class Row { public int Id { get; set; } }
        }
        """;

    [Fact]
    public void OptionChangesNothingWithoutNpgsql()
    {
        var compilation = WithoutNpgsql(RoslynTestHelpers.CreateCompilation(Source, "NoNpgsql", "input.cs"));
        Assert.Null(compilation.GetTypeByMetadataName("Npgsql.NpgsqlConnection"));

        var off = Generate(compilation, rewrite: false, out var offErrors);
        var on = Generate(compilation, rewrite: true, out var onErrors);

        Assert.Contains("InterceptsLocation", off); // the sites are intercepted as today
        Assert.DoesNotContain("Npgsql", on);
        Assert.Equal(off, on);
        Assert.Equal(0, offErrors);
        Assert.Equal(0, onErrors);
    }

    [Fact]
    public void OptionTakesEffectWithNpgsql()
    {
        // the control: the same source and option, with Npgsql referenced
        var compilation = RoslynTestHelpers.CreateCompilation(Source, "WithNpgsql", "input.cs");
        var on = Generate(compilation, rewrite: true, out var errors);

        Assert.Contains("NpgsqlHelpers", on);
        Assert.Equal(0, errors);
    }

    private static Compilation WithoutNpgsql(Compilation compilation)
        => compilation.RemoveReferences(compilation.References.Where(static r =>
            r is PortableExecutableReference { FilePath: { } path } && System.IO.Path.GetFileName(path).StartsWith("Npgsql")));

    private static string Generate(Compilation compilation, bool rewrite, out int errorCount)
    {
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new DapperInterceptorGenerator().AsSourceGenerator()],
            parseOptions: RoslynTestHelpers.ParseOptionsLatestLangVer,
            optionsProvider: rewrite ? new GlobalOptionsProvider(new Dictionary<string, string> { ["dapper.npgsql_rewrite"] = "true" }) : null);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out _);
        var generated = driver.GetRunResult().GeneratedTrees;
        errorCount = output.GetDiagnostics().Count(d => d.Severity == DiagnosticSeverity.Error && generated.Contains(d.Location.SourceTree!));
        return string.Concat(generated.Select(static t => t.ToString()));
    }
}
