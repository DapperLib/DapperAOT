using Dapper.Internal;
using Xunit;

namespace Dapper.AOT.Test;
using SqlSyntax = Dapper.SqlAnalysis.SqlSyntax; // not Dapper.SqlSyntax, the runtime copy

public class SqlTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("foo", "")]
    [InlineData("foo @bar", "bar")]
    [InlineData("foo @bar,@blap, :bloop", "bar blap bloop")]
    [InlineData("foo (@bar)", "bar")]
    [InlineData("select Id from Users where UserTypeId = {=Admin}", "")]
    [InlineData("select Id from Users where UserTypeId = {=Admin}", "Admin", true)]
    [InlineData("select Id from Users where UserTypeId = {=Admin} and A = @a", "a")]
    [InlineData("select Id from Users where UserTypeId = {=Admin} and A = @a", "a Admin", true)]
    [InlineData("""
        select *
        from SomeTable
        where x = @x
        and y = @y+@z
        """, "x y z")]
    [InlineData("""
       do thing;
       """, "")]
    public void DetectParameters(string sql, string expected, bool includeLiteralTokens = false)
    {
        Assert.Equal(expected, string.Join(" ", SqlTools.GetParameters(sql, includeLiteralTokens)));
        // the lexer agrees wherever nothing is hidden in strings or comments
        Assert.Equal(expected, string.Join(" ", SqlTools.GetParameters(sql, SqlSyntax.General, includeLiteralTokens)));
    }

    [Theory]
    // strings and comments do not refer to members
    [InlineData(SqlSyntax.General, "select 'say hi to @tony and @ben too!', @x -- @y", "x")]
    [InlineData(SqlSyntax.SqlServer, "select N'@a', [@b], @c /* @d /* @e */ @f */", "c")]
    [InlineData(SqlSyntax.PostgreSql, "select $$@a$$, E'\\'@b', @c, :d, x::e", "c d")]
    [InlineData(SqlSyntax.MySql, "select 'it\\'s @a', \"@b\", `@c`, @d, ?e # @f", "d e")]
    [InlineData(SqlSyntax.Oracle, "select q'[it's :a]', :b, @c from dual", "b")]
    // the dialect's own placeholder spellings only; General takes all of Dapper's
    [InlineData(SqlSyntax.SqlServer, "select @a, :b, ?c, $d", "a")]
    [InlineData(SqlSyntax.General, "select @a, :b, ?c, $d", "a b c d")]
    // Dapper's pseudo-positional ?x? names a member, in every dialect
    [InlineData(SqlSyntax.SqlServer, "select * from t where id = ?id?", "id")]
    // cannot vouch: the pattern match, strings included
    [InlineData(SqlSyntax.General, "select 'it\\'s @a', @b", "a b")]
    [InlineData(SqlSyntax.SqlServer, "select 'oops @a", "a")]
    public void DetectParametersBySyntax(SqlSyntax syntax, string sql, string expected)
        => Assert.Equal(expected, string.Join(" ", SqlTools.GetParameters(sql, syntax)));


    [Theory]
    [InlineData("", false)]
    [InlineData("*", true)]
    [InlineData("?", true, true)]
    [InlineData("bar", false)]
    [InlineData("bar blap", false)]
    [InlineData("name", true)]
    [InlineData("name bar", true)]
    [InlineData("bar name", true)]
    [InlineData("aname bar", false)]
    [InlineData("namea bar", false)]
    [InlineData("anamea bar", false)]
    [InlineData("bar namea", false)]
    [InlineData("bar aname", false)]
    [InlineData("bar anamea", false)]
    public void IncludeParameter(string map, bool expected, bool testExpected = false)
    {
        Assert.Equal(expected, SqlTools.IncludeParameter(map, "name", out var testActual));
        Assert.Equal(testExpected, testActual);
    }
}
