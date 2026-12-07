using Dapper.SqlAnalysis.Lexing;
using System.Linq;
using Xunit;

namespace Dapper.SqlLexing.Test;

public class SqlPseudoPositionalTokensTests
{
    private static string Names(string sql, SqlDialect dialect)
        => SqlPseudoPositionalTokens.Find(sql, dialect) is { } tokens ? string.Join(",", tokens.Select(t => t.GetParameterName(sql))) : "";

    [Theory]
    [InlineData("select 1", "")]
    [InlineData("select ?", "")]
    [InlineData("select ?b?, ?a?", "b,a")]
    [InlineData("select ?1?, ??, ?a", "")] // not a name; empty; unclosed
    [InlineData("select '?a?', ?b? -- ?c?", "b")] // not in strings or comments
    [InlineData("select /* ?a? */ ?b?", "b")]
    public void Found(string sql, string expected)
        => Assert.Equal(expected, Names(sql, SqlDialect.General));

    [Fact]
    public void CannotVouchFallsBackToEverywhere()
    {
        // an unterminated string: every match of Dapper's pattern, as vanilla
        Assert.Equal("a,b", Names("select ?a?, 'oops ?b?", SqlDialect.SqlServer));
        Assert.Equal("a,b", Names(@"select 'it\'s ?a?', ?b?", SqlDialect.General));
        Assert.Equal("b", Names(@"select 'it\'s ?a?', ?b?", SqlDialect.MySql));
    }

    [Theory]
    [InlineData("select ?a?b?", "a")] // as the pattern: the closing ? is consumed
    [InlineData("?_x1? ?é?", "_x1,é")]
    public void Everywhere(string sql, string expected)
        => Assert.Equal(expected, SqlPseudoPositionalTokens.FindEverywhere(sql) is { } t ? string.Join(",", t.Select(x => x.GetParameterName(sql))) : "");
}
