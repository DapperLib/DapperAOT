using Dapper.SqlAnalysis.Lexing;
using Npgsql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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
        int compared = 0, declined = 0, boundCompared = 0;
        var sb = new StringBuilder();
        for (int i = 0; i < iterations; i++)
        {
            sb.Clear();
            int count = rand.Next(1, 14);
            for (int j = 0; j < count; j++) sb.Append(fragments[rand.Next(fragments.Length)]);
            var sql = sb.ToString();
            if (AssertMatchesNpgsql(sql, DefaultNames, requireRewrite: false)) compared++;
            else declined++;
            // bound order needs every name referenced, so a small name set gets hits
            if (AssertBoundOrderMatchesNpgsql(sql, BoundNamesA)) boundCompared++;
            if (AssertBoundOrderMatchesNpgsql(sql, BoundNamesBA)) boundCompared++;
        }
        log.WriteLine($"seed {seed}: compared {compared}, declined {declined}, bound-order compared {boundCompared}");
        Console.WriteLine($"[fuzz] seed {seed}: compared {compared}, declined {declined}, bound-order compared {boundCompared}");
        Assert.True(boundCompared > iterations / 50, $"too few bound-order comparisons: {boundCompared}");
        // the comparison only means something if it covers a good share of the corpus
        Assert.True(compared > declined / 2, $"too few compared: {compared} vs {declined} declined");
    }

    private static readonly string[] BoundNamesA = ["a"], BoundNamesBA = ["b", "a"];

    [Theory]
    [InlineData("select @a, @b", "b,a", "select $2, $1")]
    [InlineData("select @b + @a + @b", "b,a", "select $1 + $2 + $1")]
    [InlineData("select :A, '@b' || @b", "b,a", "select $2, '@b' || $1")]
    [InlineData("select @a;", "a", "select $1")]
    public void RewritesInBoundOrder(string sql, string names, string expected)
    {
        Assert.True(NpgsqlRewriter.TryRewriteInBoundOrder(sql, names.Split(','), out var text, out var decline), decline.ToString());
        Assert.Equal(expected, text);
        Assert.True(AssertBoundOrderMatchesNpgsql(sql, names.Split(',')));
    }

    [Theory]
    [InlineData("select @a", "a,b", nameof(NpgsqlRewriteDecline.UnreferencedParameter))]
    [InlineData("select @a -- @b", "a,b", nameof(NpgsqlRewriteDecline.UnreferencedParameter))]
    [InlineData("select @a; select @a", "a", nameof(NpgsqlRewriteDecline.MultipleStatements))]
    [InlineData("select @a; select @b", "a,b", nameof(NpgsqlRewriteDecline.UnreferencedParameter))]
    [InlineData("select E'it''s', @a", "a", nameof(NpgsqlRewriteDecline.NpgsqlMisparse))]
    public void DeclinesInBoundOrder(string sql, string names, string expected)
    {
        Assert.False(NpgsqlRewriter.TryRewriteInBoundOrder(sql, names.Split(','), out _, out var decline));
        Assert.Equal(expected, decline.ToString());
    }

    /// <summary>
    /// Bound order only renumbers: with each <c>$k</c> read as the name it binds, the text must be
    /// Npgsql's, and Npgsql must send exactly the bound parameters.
    /// </summary>
    /// <returns>Whether a comparison happened (false: the rewriter declined).</returns>
    private static bool AssertBoundOrderMatchesNpgsql(string sql, string[] names)
    {
        if (Regex.IsMatch(sql, @"\$\d")) return false;
        if (!NpgsqlRewriter.TryRewriteInBoundOrder(sql, names, out var ours, out _)) return false;
        var theirs = Assert.Single(NpgsqlParser.Parse(sql, names));
        Assert.Equal(names.OrderBy(static n => n), theirs.Parameters.OrderBy(static n => n));

        var expected = Canonical(theirs.Text, k => theirs.Parameters[k - 1]);
        var actual = Canonical(ours, k => names[k - 1]);
        if (expected != actual)
        {
            Assert.Fail($"""
                bound order diverged from Npgsql for: {Escape(sql)}
                npgsql: {Escape(expected)}
                ours:   {Escape(actual)}
                """);
        }
        return true;

        // textual, not by re-tokenizing the output: a placeholder glued to identifier text
        // ("x@a" => "x$1") no longer lexes as one; inputs already holding "$<digit>" are skipped
        static string Canonical(string text, Func<int, string> nameOf)
            => Regex.Replace(text, @"\$(\d+)", m => "{" + nameOf(int.Parse(m.Groups[1].Value)) + "}");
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
