using Dapper.SqlAnalysis.Lexing;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace Dapper.SqlLexing.Test;

public class SqlTokenizerTests
{
    public static TheoryData<string> Dialects => new()
    {
        nameof(SqlDialect.PostgreSql), nameof(SqlDialect.SQLite), nameof(SqlDialect.SqlServer),
        nameof(SqlDialect.MySql), nameof(SqlDialect.Oracle), nameof(SqlDialect.General),
    };

    private static SqlDialect Dialect(string name) => name switch
    {
        nameof(SqlDialect.PostgreSql) => SqlDialect.PostgreSql,
        nameof(SqlDialect.SQLite) => SqlDialect.SQLite,
        nameof(SqlDialect.SqlServer) => SqlDialect.SqlServer,
        nameof(SqlDialect.MySql) => SqlDialect.MySql,
        nameof(SqlDialect.Oracle) => SqlDialect.Oracle,
        nameof(SqlDialect.General) => SqlDialect.General,
        _ => throw new ArgumentOutOfRangeException(nameof(name)),
    };

    private static string KindsOf(string sql, SqlDialect dialect)
        => string.Join(",", SqlTokenizer.Tokenize(sql, dialect).Select(t => t.Kind));

    [Theory]
    [MemberData(nameof(Dialects))]
    public void TokensCoverEveryCharacterExactlyOnce(string dialect)
    {
        string[] fragments = ["@a", ":a", "?a", "$a", "?", "?1", "?a?", "{=a}", "{", "}", "=", "$1", "$$", "'", "\"", "[", "]", "`", "#", "--", "-- ", "/*", "*/", "\n", " ", ";", "(", ")", "x", "q", "n", "q'[", "]'", "E'", "\\", "1", "αβ"];
        var rand = new Random(42);
        var sb = new StringBuilder();
        for (int i = 0; i < 10_000; i++)
        {
            sb.Clear();
            int count = rand.Next(1, 12);
            for (int j = 0; j < count; j++) sb.Append(fragments[rand.Next(fragments.Length)]);
            var sql = sb.ToString();

            int expected = 0;
            foreach (var token in SqlTokenizer.Tokenize(sql, Dialect(dialect)))
            {
                Assert.Equal(expected, token.Start);
                Assert.True(token.Length > 0);
                expected = token.End;
            }
            Assert.Equal(sql.Length, expected);
        }
    }

    [Theory]
    [MemberData(nameof(Dialects))]
    public void SkimYieldsTheFullScanLessWhatItSkips(string dialect)
    {
        // skimming jumps over whitespace, words, numbers and inert symbols; everything else must
        // come out exactly as a full scan produces it, state (E'' strings, $ after an identifier,
        // continuations) included
        string[] fragments = ["@a", ":a", "@e", "?a", "$a", "?", "?1", "?a?", "{=a}", "{", "}", "$1", "$$", "$t$", "'", "\"", "[", "]", "`", "#", "--", "-- ", "/*", "*/", "\n", " ", ";", "(", ")", "x", "e", "q", "n", "q'<", ">'", "E'", "\\", "1", ".", "=", "αβ", "::", "@@"];
        var lexer = Dialect(dialect);
        var rand = new Random(7);
        var sb = new StringBuilder();
        for (int i = 0; i < 20_000; i++)
        {
            sb.Clear();
            int count = rand.Next(1, 16);
            for (int j = 0; j < count; j++) sb.Append(fragments[rand.Next(fragments.Length)]);
            var sql = sb.ToString();

            var expected = SqlTokenizer.Tokenize(sql, lexer).Where(t => t.Kind switch
            {
                SqlTokenKind.Whitespace or SqlTokenKind.Word or SqlTokenKind.Number => false,
                SqlTokenKind.Symbol => lexer.IsSkimStart(sql[t.Start]),
                _ => true,
            }).ToList();

            var actual = new System.Collections.Generic.List<SqlToken>();
            var scanner = new SqlScanner(sql, lexer, skim: true);
            while (scanner.TryNext(out var token)) actual.Add(token);

            Assert.True(expected.SequenceEqual(actual), $"{dialect}: {sql}");
        }
    }

    [Theory]
    [InlineData("$a$ $ab$ x $ab$ $a$ @p", "DollarString,Whitespace,NamedParameter")] // a longer tag sharing the prefix does not close it
    [InlineData("$a$ $a", "DollarString")] // unterminated: a partial closing tag at the end
    public void DollarQuoteTags(string sql, string expected)
        => Assert.Equal(expected, string.Join(",", SqlTokenizer.Tokenize(sql, SqlDialect.PostgreSql).Select(t => t.Kind)));

    [Theory]
    // the shared core: the same text lexes the same way everywhere
    [InlineData("PostgreSql", "select 'a''b', \"c\" -- x", "Word,Whitespace,String,Symbol,Whitespace,QuotedIdentifier,Whitespace,LineComment")]
    [InlineData("SQLite", "select 'a''b', \"c\" -- x", "Word,Whitespace,String,Symbol,Whitespace,QuotedIdentifier,Whitespace,LineComment")]
    [InlineData("General", "select 'a''b', \"c\" -- x", "Word,Whitespace,String,Symbol,Whitespace,QuotedIdentifier,Whitespace,LineComment")]
    // the switches: nesting, quoting, placeholder forms
    [InlineData("PostgreSql", "/* /* */ */", "BlockComment")]
    [InlineData("SQLite", "/* /* */ */", "BlockComment,Whitespace,Symbol,Symbol")]
    [InlineData("PostgreSql", "[a]", "Symbol,Word,Symbol")]
    [InlineData("SQLite", "[a] `b`", "QuotedIdentifier,Whitespace,QuotedIdentifier")]
    [InlineData("PostgreSql", "$1 $$x$$ @a :b ::c", "PositionalParameter,Whitespace,DollarString,Whitespace,NamedParameter,Whitespace,NamedParameter,Whitespace,Symbol,Symbol,Word")]
    [InlineData("SQLite", "? ?2 @a :b $c", "PositionalParameter,Whitespace,PositionalParameter,Whitespace,NamedParameter,Whitespace,NamedParameter,Whitespace,NamedParameter")]
    [InlineData("General", "? $1 @a :b ?c $d", "PositionalParameter,Whitespace,Symbol,Number,Whitespace,NamedParameter,Whitespace,NamedParameter,Whitespace,NamedParameter,Whitespace,NamedParameter")]
    // SQL Server: only @, brackets, nested comments, N'' and a literal backslash
    [InlineData("SqlServer", "@a :b $c ? @@x [y z] N'q' 'C:\\' /* /* */ */", "NamedParameter,Whitespace,Symbol,Word,Whitespace,Symbol,Word,Whitespace,Symbol,Whitespace,Symbol,Symbol,Word,Whitespace,QuotedIdentifier,Whitespace,Word,String,Whitespace,String,Whitespace,BlockComment")]
    // MySQL: backslash escapes in both quotes, both are strings, # comments, -- only before a space
    [InlineData("MySql", "'it\\'s @a' \"q\\\"@b\" ?c ? #@d\n`e` 1--1 -- x", "String,Whitespace,String,Whitespace,NamedParameter,Whitespace,PositionalParameter,Whitespace,LineComment,Whitespace,QuotedIdentifier,Whitespace,Number,Symbol,Symbol,Number,Whitespace,LineComment")]
    // Oracle: :name only, and q'' quoting with paired or repeated delimiters
    [InlineData("Oracle", "q'[it's @a]' nQ'{x}' Q'!a'b!' xq'c' :b @c", "Word,String,Whitespace,Word,String,Whitespace,Word,String,Whitespace,Word,String,Whitespace,NamedParameter,Whitespace,Symbol,Word")]
    // Dapper's own tokens, in every dialect; {= after a word is not one
    [InlineData("PostgreSql", "?a? {=b} x{=c} {=}", "PseudoPositionalParameter,Whitespace,LiteralToken,Whitespace,Word,Symbol,Symbol,Word,Symbol,Whitespace,Symbol,Symbol,Symbol")]
    [InlineData("SqlServer", "?a??b? ?1a?", "PseudoPositionalParameter,PseudoPositionalParameter,Whitespace,Symbol,Number,Word,Symbol")]
    [InlineData("MySql", "?a? ?a ?", "PseudoPositionalParameter,Whitespace,NamedParameter,Whitespace,PositionalParameter")]
    [InlineData("General", "where x in @ids unknown and y = {=z}", "Word,Whitespace,Word,Whitespace,Word,Whitespace,NamedParameter,Whitespace,Word,Whitespace,Word,Whitespace,Word,Whitespace,Symbol,Whitespace,LiteralToken")]
    [InlineData("PostgreSql", "E'\\'' x", "Word,EscapeString,Whitespace,Word")]
    [InlineData("PostgreSql", "E'it''s' x", "Word,EscapeString,Whitespace,Word")]
    [InlineData("PostgreSql", "$q$a$q$$t$b$t$", "DollarString,DollarString")]
    [InlineData("PostgreSql", "x$t$b$t$", "Word,Symbol,Word,Symbol,Word,Symbol,Word,Symbol")]
    // no escape strings in general SQL: the backslash is literal, then a doubled quote, then unterminated
    [InlineData("General", "E'\\'' x", "Word,String")]
    public void Kinds(string dialect, string sql, string expected)
        => Assert.Equal(expected, KindsOf(sql, Dialect(dialect)));

    [Theory]
    [InlineData("@abc", "abc")]
    [InlineData("?abc?", "abc")]
    [InlineData("{=abc}", "abc")]
    public void ParameterNames(string sql, string expected)
    {
        var token = Assert.Single(SqlTokenizer.Tokenize(sql, SqlDialect.General));
        Assert.Equal(expected, token.GetParameterName(sql));
        Assert.True(token.IsParameterNamed(sql, "ABC"));
        Assert.False(token.IsParameterNamed(sql, "ab"));
        Assert.False(token.IsParameterNamed(sql, "abcd"));
    }

    [Theory]
    // the guess (General) flags vendor quoting it cannot be sure of
    [InlineData("General", "select 'it\\'s', @x", true)] // MySQL would read one string
    [InlineData("General", "select 'C:\\temp', @x", true)] // ... and here, its escape
    [InlineData("General", "select E'\\'', @x", true)]
    [InlineData("General", "select E'x', @x", true)] // the prefix alone: E'' in PostgreSQL
    [InlineData("General", "select q'[it's]', @x", true)]
    [InlineData("General", "select _utf8'x', @x", true)]
    [InlineData("General", "select $$it's$$, @x", true)]
    [InlineData("General", "select $t$x$t$, @x", true)]
    [InlineData("General", "select \"a\\\", @x", true)]
    [InlineData("General", "select N'x', X'0F', b'1', @e'y', \"q\", @x", false)]
    [InlineData("General", "select a$b, $c, @x", false)]
    [InlineData("General", "select 'it''s', @x -- it's", false)]
    [InlineData("General", "select 'oops, @x", true)] // unterminated, in every dialect
    // a known dialect is sure of its own quoting
    [InlineData("SqlServer", "select 'C:\\temp', N'x', @x", false)]
    [InlineData("MySql", "select 'it\\'s', _utf8'x', @x", false)]
    [InlineData("PostgreSql", "select E'\\'', $$it's$$, @x", false)]
    [InlineData("Oracle", "select q'[it's]', :x", false)]
    [InlineData("SqlServer", "select 'oops, @x", true)]
    public void Doubt(string dialect, string sql, bool expected)
        => Assert.Equal(expected, SqlTokenizer.Tokenize(sql, Dialect(dialect)).Any(t => t.IsDoubtful));
}
