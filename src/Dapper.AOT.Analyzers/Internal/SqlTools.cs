using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Dapper.SqlAnalysis;
using Dapper.SqlAnalysis.Lexing;

namespace Dapper.Internal;

internal static class SqlTools
{
    // [?@:]                 start with one of "? @ :" to denote parameter
    // (                     capturing group
    //      [\p{L}_]         underscore or letter character
    //      [\p{L}\p{N}_]*   any number of underscore, letter or number characters
    // )
    private const RegexOptions SharedRegexOptions = RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.CultureInvariant;
    private static readonly Regex ParameterRegex = new(@"(?<![?@:$\p{L}\p{N}_])[?@:$]([\p{L}_][\p{L}\p{N}_]*)", SharedRegexOptions);
    public const string ParameterPrefixCharacters = "?@:$";

    internal static readonly Regex LiteralTokens = new(@"(?<![\p{L}\p{N}_])\{=([\p{L}\p{N}_]+)\}", SharedRegexOptions);

    public static ImmutableHashSet<string> GetUniqueParameters(string? sql, SqlSyntax syntax, bool includeLiteralTokens = false)
        => ImmutableHashSet.Create(StringComparer.InvariantCultureIgnoreCase, GetParameters(sql, syntax, includeLiteralTokens));

    /// <summary>The shared lexer's dialect for a <see cref="SqlSyntax"/>; the general one for anything else.</summary>
    public static SqlDialect GetDialect(SqlSyntax syntax) => syntax switch
    {
        SqlSyntax.SqlServer => SqlDialect.SqlServer,
        SqlSyntax.PostgreSql => SqlDialect.PostgreSql,
        SqlSyntax.MySql => SqlDialect.MySql,
        SqlSyntax.Oracle => SqlDialect.Oracle,
        SqlSyntax.SQLite => SqlDialect.SQLite,
        _ => SqlDialect.General,
    };

    /// <summary>
    /// The members the SQL refers to: named placeholders (<c>@x</c>, <c>:x</c>, ... as the dialect
    /// spells them) and Dapper's pseudo-positional <c>?x?</c>, then, optionally, literal tokens
    /// <c>{=x}</c>. Names inside strings and comments are not references. Where the lexer cannot
    /// vouch for the text (an unterminated string, or vendor quoting it cannot be sure of), this
    /// falls back to the pattern match, which over-includes rather than miss one.
    /// </summary>
    public static string[] GetParameters(string? sql, SqlSyntax syntax, bool includeLiteralTokens = false)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return [];
        }
        List<string>? names = null, literals = null;
        var scanner = new SqlScanner(sql!, GetDialect(syntax), skim: true);
        while (scanner.TryNext(out var token))
        {
            if (token.IsDoubtful)
            {
                return GetParameters(sql, includeLiteralTokens);
            }
            switch (token.Kind)
            {
                case SqlTokenKind.NamedParameter or SqlTokenKind.PseudoPositionalParameter:
                    (names ??= []).Add(token.GetParameterName(sql!));
                    break;
                case SqlTokenKind.LiteralToken when includeLiteralTokens:
                    (literals ??= []).Add(token.GetParameterName(sql!));
                    break;
            }
        }
        if (literals is not null)
        {
            (names ??= []).AddRange(literals);
        }
        return names is null ? [] : names.ToArray();
    }

    public static bool IncludeParameter(string map, string name, out bool test)
    {
        test = false;
        if (string.IsNullOrWhiteSpace(map))
        {
            return false;
        }
        if (map == "?")
        {
            test = true;
            return true;
        }
        if (map == "*")
        {
            return true;
        }
        int start = 0, index;
        while ((index = map.IndexOf(name, start, StringComparison.InvariantCultureIgnoreCase)) >= 0)
        {
            if (
                (index == 0 || map[index-1] == ' ') // isn't "foo" in "somefoo"
                &&
                ((index + name.Length == map.Length) || map[index + name.Length] == ' ') // isn't "foo" in "foothing"
                )
            {
                return true;
            }
            start = index + name.Length;
        }
        return false;

    }

    /// <summary>
    /// The pattern match: every <c>[?@:$]name</c> and, optionally, <c>{=name}</c>, wherever it
    /// appears, strings and comments included.
    /// </summary>
    public static string[] GetParameters(string? sql, bool includeLiteralTokens = false)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return [];
        }

        var parameterMatches = ParameterRegex.Matches(sql);
        if (!includeLiteralTokens)
        {
            if (parameterMatches.Count == 0)
            {
                return [];
            }
            var parameters = new string[parameterMatches.Count];
            for (int i = 0; i < parameters.Length; i++)
            {
                parameters[i] = parameterMatches[i].Groups[1].Value;
            }
            return parameters;
        }

        var literalMatches = LiteralTokens.Matches(sql);
        if (parameterMatches.Count == 0 && literalMatches.Count == 0)
        {
            return [];
        }
        var arr = new string[parameterMatches.Count + literalMatches.Count];
        for (int i = 0; i < parameterMatches.Count; i++)
        {
            arr[i] = parameterMatches[i].Groups[1].Value;
        }
        for (int i = 0; i < literalMatches.Count; i++)
        {
            arr[parameterMatches.Count + i] = literalMatches[i].Groups[1].Value;
        }
        return arr;
    }
}
