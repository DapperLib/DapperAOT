using Dapper.SqlAnalysis.Lexing;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace Dapper.AOT.Test;

public class SqlTokenizerTests
{
    public static TheoryData<string> Dialects => new() { nameof(SqlDialect.PostgreSql), nameof(SqlDialect.SQLite), nameof(SqlDialect.General) };

    private static SqlDialect Dialect(string name) => name switch
    {
        nameof(SqlDialect.PostgreSql) => SqlDialect.PostgreSql,
        nameof(SqlDialect.SQLite) => SqlDialect.SQLite,
        nameof(SqlDialect.General) => SqlDialect.General,
        _ => throw new ArgumentOutOfRangeException(nameof(name)),
    };

    [Theory]
    [MemberData(nameof(Dialects))]
    public void TokensCoverEveryCharacterExactlyOnce(string dialect)
    {
        string[] fragments = ["@a", ":a", "?", "?1", "$1", "$$", "'", "\"", "[", "]", "`", "#", "--", "/*", "*/", "\n", " ", ";", "(", ")", "x", "E'", "\\", "1", "αβ"];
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
    [InlineData("General", "? $1 @a :b", "Symbol,Whitespace,Symbol,Number,Whitespace,NamedParameter,Whitespace,NamedParameter")]
    [InlineData("PostgreSql", "E'\\'' x", "Word,EscapeString,Whitespace,Word")]
    [InlineData("PostgreSql", "E'it''s' x", "Word,EscapeString,Whitespace,Word")]
    [InlineData("PostgreSql", "$q$a$q$$t$b$t$", "DollarString,DollarString")]
    [InlineData("PostgreSql", "x$t$b$t$", "Word,Symbol,Word,Symbol,Word,Symbol,Word,Symbol")]
    // no escape strings in general SQL: the backslash is literal, then a doubled quote, then unterminated
    [InlineData("General", "E'\\'' x", "Word,String")]
    public void Kinds(string dialect, string sql, string expected)
        => Assert.Equal(expected, string.Join(",", SqlTokenizer.Tokenize(sql, Dialect(dialect)).Select(t => t.Kind)));
}
