using Dapper.SqlAnalysis.Lexing;
using System.Linq;
using Xunit;

namespace Dapper.SqlLexing.Test;

public class SqlLiteralTokensTests
{
    private static string Names(string sql, SqlDialect dialect)
        => SqlLiteralTokens.Find(sql, dialect) is { } tokens ? string.Join(",", tokens.Select(t => t.GetParameterName(sql))) : "";

    [Theory]
    [InlineData("select 1", "")]
    [InlineData("select {=a}, {=b}", "a,b")]
    [InlineData("select x{=a}, {=}, {=b", "")] // after a word; empty; unclosed
    [InlineData("select '{=a}', {=b} -- {=c}", "b")] // not in strings or comments
    [InlineData("select /* {=a} */ {=b}", "b")]
    public void Found(string sql, string expected)
        => Assert.Equal(expected, Names(sql, SqlDialect.General));

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("{", false)]
    [InlineData("{=", true)]
    [InlineData("=", false)]
    [InlineData("select { } = {x {=", true)]
    [InlineData("select {{=a}", true)]
    [InlineData("select a = {b} = c {", false)]
    public void MayContain(string? sql, bool expected)
        => Assert.Equal(expected, SqlLiteralTokens.MayContain(sql));

    [Fact]
    public void CannotVouchFallsBackToEverywhere()
    {
        // an unterminated string: every {=name}, as Dapper's pattern did, so none is left behind
        Assert.Equal("a,b", Names("select {=a}, 'oops {=b}", SqlDialect.SqlServer));
        // vendor quoting General cannot be sure of
        Assert.Equal("a,b", Names(@"select 'it\'s {=a}', {=b}", SqlDialect.General));
        // ... that MySQL can
        Assert.Equal("b", Names(@"select 'it\'s {=a}', {=b}", SqlDialect.MySql));
    }

    [Fact]
    public void Replace()
    {
        const string sql = "select {=a}, '{=a}', {=b}, {=c}";
        var tokens = SqlLiteralTokens.Find(sql, SqlDialect.General)!;
        Assert.Equal("select 1, '{=a}', {=b}, 33", SqlLiteralTokens.Replace(sql, tokens, ["1", null, "33"]));
    }
}
