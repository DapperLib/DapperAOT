using Dapper.SqlAnalysis.Lexing;
using Npgsql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Xunit;

namespace Dapper.AOT.Test;

/// <summary>
/// The build-time PostgreSQL rewrite lexes as the server does, and promises the same result as
/// Npgsql's runtime parser wherever that parser is right. Npgsql is the oracle: hand-written
/// expectations for readability, then the same and a fuzzed corpus compared against its own
/// <c>SqlQueryParser</c>, reached by reflection (test code only). Known Npgsql misparses decline
/// (<see cref="NpgsqlRewriteDecline.NpgsqlMisparse"/>), so a divergence here is always news:
/// either our bug, or a new Npgsql one to classify. Declining is always safe.
/// </summary>
public class NpgsqlRewriterTests(ITestOutputHelper log)
{
    private static readonly string[] DefaultNames = ["a", "b", "ab", "x1"];

    [Theory]
    [InlineData("select 1", "select 1", "")]
    [InlineData("select @a", "select $1", "a")]
    [InlineData("select @a, @b, @a", "select $1, $2, $1", "a,b")]
    [InlineData("select :a, @A", "select $1, $1", "a")]
    [InlineData("select @b + @a", "select $1 + $2", "b,a")]
    [InlineData("select @unknown, @a", "select @unknown, $1", "a")]
    [InlineData("select x::int, @a", "select x::int, $1", "a")]
    [InlineData("select @@a", "select @@a", "")]
    [InlineData("select '@a', \"@a\", @a", "select '@a', \"@a\", $1", "a")]
    [InlineData("select 'it''s @a', @a", "select 'it''s @a', $1", "a")]
    [InlineData("select $$ @a $$, $q$ @a $q$, @a", "select $$ @a $$, $q$ @a $q$, $1", "a")]
    [InlineData("select @a -- @b\n, /* @b /* @b */ @b */ @b", "select $1 -- @b\n, /* @b /* @b */ @b */ $2", "a,b")]
    [InlineData("select arr[1:2], @a", "select arr[1:2], $1", "a")]
    [InlineData("select @a.b", "select @a.b", "")]
    [InlineData("select j @> @a, j ?| @b", "select j @> $1, j ?| $2", "a,b")]
    [InlineData("select @a;", "select $1", "a")]
    [InlineData("select @a; select @b, @a", "select $1|select $1, $2", "a|b,a")]
    [InlineData("select @a;  \n  ", "select $1", "a")]
    [InlineData("select (1; 2), @a; select 3", "select (1; 2), $1|select 3", "a|")]
    [InlineData("select 1; -- trailing", "select 1|-- trailing", "|")]
    public void Rewrites(string sql, string expectedStatements, string expectedParameters)
    {
        Assert.True(NpgsqlRewriter.TryRewrite(sql, DefaultNames, out var statements, out var decline), decline.ToString());
        Assert.Equal(expectedStatements, string.Join("|", statements.Select(s => s.Text)));
        Assert.Equal(expectedParameters, string.Join("|", statements.Select(s => string.Join(",", s.Parameters.Select(i => DefaultNames[i])))));

        AssertMatchesNpgsql(sql, DefaultNames);
    }

    [Theory]
    [InlineData("select 'unterminated @a", nameof(NpgsqlRewriteDecline.Unterminated))]
    [InlineData("select /* unterminated @a", nameof(NpgsqlRewriteDecline.Unterminated))]
    [InlineData("select $$ unterminated @a", nameof(NpgsqlRewriteDecline.Unterminated))]
    [InlineData("select 1); select @a", nameof(NpgsqlRewriteDecline.UnbalancedParentheses))]
    [InlineData("select $1, @a", nameof(NpgsqlRewriteDecline.MixedPlaceholders))]
    [InlineData("select 1;; select @a", nameof(NpgsqlRewriteDecline.EmptyStatement))]
    [InlineData("select x'\\', @a", nameof(NpgsqlRewriteDecline.BackslashInString))]
    // Npgsql misreads these; we decline rather than copy it (see NpgsqlRewriteDecline.NpgsqlMisparse)
    [InlineData("select 1; @a", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    [InlineData("select 1;\n:a", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    [InlineData("select 1; $$ ; @a $$", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    [InlineData("select 1; E'x'", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    [InlineData("select E'it''s \\' @a'", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    [InlineData("select E'it''s'", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    public void Declines(string sql, string expected)
    {
        Assert.False(NpgsqlRewriter.TryRewrite(sql, DefaultNames, out _, out var decline));
        Assert.Equal(expected, decline.ToString());
    }

    [Theory]
    [InlineData("select * from t where id in @ids", "select * from t where id = any($1)")]
    [InlineData("select * from t where id IN @ids and x = @a", "select * from t where id = any($1) and x = $2")]
    [InlineData("select * from t where id not in @ids", "select * from t where id <> all($1)")]
    [InlineData("select * from t where id NOT /* c */ IN -- c\n @ids", "select * from t where id <> all($1)")]
    [InlineData("select * from t where a in @ids or b not in @ids", "select * from t where a = any($1) or b <> all($1)")]
    [InlineData("select * from t where id = any(@ids)", "select * from t where id = any($1)")] // already array-shaped: as Dapper binds it
    [InlineData("select @ids", "select $1")]
    [InlineData("select * from t where id in (@ids)", "select * from t where id in ($1)")] // not Dapper's list form: left alone
    [InlineData("select * from t where x = @a and id in @a", "select * from t where x = $1 and id in $1")] // not a list member
    [InlineData("select 1 where 1 in @ids; select 2 where 2 not in @ids", "select 1 where 1 = any($1)|select 2 where 2 <> all($1)")]
    public void RewritesListPlaceholders(string sql, string expected)
    {
        // "ids" is a list member; "a" is not
        Assert.True(NpgsqlRewriter.TryRewrite(sql, ["ids", "a"], [true, false], out var statements, out var decline), decline.ToString());
        Assert.Equal(expected, string.Join("|", statements.Select(s => s.Text)));
    }

    [Fact]
    public void DeclinesListSuffix()
    {
        // Dapper's "in @ids unknown" hint has no array equivalent here
        Assert.False(NpgsqlRewriter.TryRewrite("select * from t where id in @ids unknown", ["ids"], [true], out _, out var decline));
        Assert.Equal(NpgsqlRewriteDecline.UnsupportedListSyntax, decline);
    }

    [Theory]
    [InlineData("select * from t where id = ?a?")]
    [InlineData("select * from t where id = {=a}")]
    public void DeclinesDapperTokens(string sql)
    {
        // pseudo-positional and literal tokens stay on today's path, rather than being copied into the SQL
        Assert.False(NpgsqlRewriter.TryRewrite(sql, ["a"], out _, out var decline));
        Assert.Equal(NpgsqlRewriteDecline.DapperTokens, decline);
    }

    [Fact]
    public void DeclinesNamesDifferingOnlyByCase()
    {
        Assert.False(NpgsqlRewriter.TryRewrite("select @a", ["a", "A"], out _, out var decline));
        Assert.Equal(NpgsqlRewriteDecline.AmbiguousNames, decline);
    }

    [Fact]
    public void NativePlaceholdersAloneAreLeftAsWritten()
    {
        // nothing named is bound, so Npgsql would send this untouched; so do we
        Assert.True(NpgsqlRewriter.TryRewrite("select $1, @unknown", DefaultNames, out var statements, out _));
        Assert.Equal("select $1, @unknown", Assert.Single(statements).Text);
    }

    [Theory]
    [InlineData("select E'\\'@a', @a")]
    [InlineData("select e'\\\\', @a")]
    [InlineData("select E'a'\n'\\'@a', @a")]
    [InlineData("select E'a'\n-- comment\n'\\'@a', @a")]
    [InlineData("select E'a' '\\', @a")]
    public void EscapeStringsMatchNpgsql(string sql) => AssertMatchesNpgsql(sql, DefaultNames, requireRewrite: false);

    [Fact]
    public void FuzzedCorpusMatchesNpgsql()
    {
        string[] fragments =
        [
            "@a", "@b", ":a", ":ab", "@ab", "@x1", "@A", "@@a", "::a", "@a.b", "@1", ":2",
            "'", "''", "\"", "E'", "e'", "\\", "$$", "$t$", "$1", "$", "$e", "--", "/*", "*/", "/",
            "\n", "\r\n", " ", "\t", ";", "(", ")", "[", "]", ",", ".", "x", "e", "E", "1",
            "@", ":", "-", "*", "select ", "'it''s'", "E'\\''", "$q$;@a$q$", "αβ", "ü", "_",
        ];
        // CI runs a fixed corpus; for a local soak, set DAPPERAOT_FUZZ=iterations[,seed]
        var soak = Environment.GetEnvironmentVariable("DAPPERAOT_FUZZ")?.Split(',');
        int iterations = soak is { Length: > 0 } ? int.Parse(soak[0]) : 50_000;
        int seed = soak is { Length: > 1 } ? int.Parse(soak[1]) : 20261205;
        var rand = new Random(seed);
        int compared = 0, declined = 0;
        var sb = new StringBuilder();
        for (int i = 0; i < iterations; i++)
        {
            sb.Clear();
            int count = rand.Next(1, 14);
            for (int j = 0; j < count; j++) sb.Append(fragments[rand.Next(fragments.Length)]);
            if (AssertMatchesNpgsql(sb.ToString(), DefaultNames, requireRewrite: false)) compared++;
            else declined++;
        }
        log.WriteLine($"seed {seed}: compared {compared}, declined {declined}");
        Console.WriteLine($"[fuzz] seed {seed}: compared {compared}, declined {declined}");
        // the comparison only means something if it covers a good share of the corpus
        Assert.True(compared > declined / 2, $"too few compared: {compared} vs {declined} declined");
    }

    /// <returns>Whether a comparison happened (false: the rewriter declined).</returns>
    private static bool AssertMatchesNpgsql(string sql, string[] names, bool requireRewrite = true)
    {
        if (!NpgsqlRewriter.TryRewrite(sql, names, out var ours, out var decline))
        {
            Assert.False(requireRewrite, $"declined ({decline}): {sql}");
            return false;
        }
        var theirs = NpgsqlParser.Parse(sql, names);

        var expected = string.Join("\n---\n", theirs.Select(s => s.Text + " <= " + string.Join(",", s.Parameters)));
        var actual = string.Join("\n---\n", ours.Select(s => s.Text + " <= " + string.Join(",", s.Parameters.Select(i => names[i]))));
        if (expected != actual)
        {
            Assert.Fail($"""
                diverged from Npgsql for: {Escape(sql)}
                npgsql: {Escape(expected)}
                ours:   {Escape(actual)}
                """);
        }
        return true;
    }

    private static string Escape(string s) => s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");

    /// <summary>Drives Npgsql's internal parser in command mode, as a named-parameter command would.</summary>
    private static class NpgsqlParser
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly Type ParserType = typeof(NpgsqlCommand).Assembly.GetType("Npgsql.SqlQueryParser", throwOnError: true)!;
        private static readonly MethodInfo Parse_ = ParserType.GetMethods(Any)
            .Single(m => m.Name == "ParseRawQuery" && m.GetParameters() is { Length: 3 } p && p[0].ParameterType == typeof(NpgsqlCommand));
        private static readonly PropertyInfo BatchCommands = typeof(NpgsqlCommand).GetProperty("InternalBatchCommands", Any)
            ?? throw new MissingMemberException(nameof(NpgsqlCommand), "InternalBatchCommands");
        private static readonly PropertyInfo FinalCommandText = typeof(NpgsqlBatchCommand).GetProperty("FinalCommandText", Any)
            ?? throw new MissingMemberException(nameof(NpgsqlBatchCommand), "FinalCommandText");
        private static readonly PropertyInfo PositionalParameters = typeof(NpgsqlBatchCommand).GetProperty("PositionalParameters", Any)
            ?? throw new MissingMemberException(nameof(NpgsqlBatchCommand), "PositionalParameters");

        public static List<(string Text, string[] Parameters)> Parse(string sql, string[] names)
        {
            using var cmd = new NpgsqlCommand(sql);
            foreach (var name in names) cmd.Parameters.Add(new NpgsqlParameter { ParameterName = name, Value = 0 });
            var parser = Activator.CreateInstance(ParserType, nonPublic: true);
            Parse_.Invoke(parser, [cmd, true, false]);

            var result = new List<(string, string[])>();
            foreach (var batchCommand in (IEnumerable)BatchCommands.GetValue(cmd)!)
            {
                var text = (string)FinalCommandText.GetValue(batchCommand)!;
                var ps = ((IEnumerable<NpgsqlParameter>)PositionalParameters.GetValue(batchCommand)!)
                    .Select(p => p.ParameterName).ToArray();
                result.Add((text, ps));
            }
            return result;
        }
    }
}
