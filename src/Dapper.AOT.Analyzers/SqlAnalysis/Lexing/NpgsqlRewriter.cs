using Dapper.CodeAnalysis.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dapper.SqlAnalysis.Lexing;

/// <summary>One statement of a rewritten command, in PostgreSQL's native placeholder form.</summary>
internal readonly struct RewrittenStatement : IEquatable<RewrittenStatement>
{
    public RewrittenStatement(string text, EquatableArray<int> parameters)
    {
        Text = text;
        Parameters = parameters;
    }

    /// <summary>The statement text, with <c>$1..$n</c> in place of named placeholders.</summary>
    public string Text { get; }

    /// <summary>
    /// For each <c>$k</c> (k = index + 1), the index into the bound names that supplies it.
    /// A name used several times in one statement appears once.
    /// </summary>
    public EquatableArray<int> Parameters { get; }

    public bool Equals(RewrittenStatement other) => Text == other.Text && Parameters.Equals(other.Parameters);
    public override bool Equals(object? obj) => obj is RewrittenStatement other && Equals(other);
    public override int GetHashCode() => Text.GetHashCode();
    public override string ToString() => Text;
}

internal enum NpgsqlRewriteDecline
{
    None,
    /// <summary>A string, identifier or comment runs off the end of the text.</summary>
    Unterminated,
    /// <summary>A <c>)</c> without a <c>(</c>; Npgsql then stops splitting on semicolons.</summary>
    UnbalancedParentheses,
    /// <summary>Native <c>$1</c> placeholders alongside named ones that would be rewritten.</summary>
    MixedPlaceholders,
    /// <summary>Two bound names that differ only by case; Npgsql's lookup has a legacy mode for that.</summary>
    AmbiguousNames,
    /// <summary>
    /// A string containing a backslash whose escape-ness depends on a lexical corner, or on
    /// <c>standard_conforming_strings</c> being off.
    /// </summary>
    BackslashInString,
    /// <summary>An empty statement, e.g. <c>;;</c>.</summary>
    EmptyStatement,
    /// <summary>
    /// SQL that Npgsql's runtime parser reads differently from the server. We decline rather
    /// than emit either reading: the correct one would make behaviour depend on whether the
    /// connection is wrapped (a wrapped command still goes through Npgsql's parser), and
    /// copying the wrong one is not a goal. Known cases, Npgsql 8-10:
    /// <list type="bullet">
    /// <item>a statement after a top-level <c>;</c> that starts with <c>@</c>, <c>:</c>,
    /// <c>$</c> or <c>E'</c> - Npgsql treats that first character as preceded by itself, so a
    /// placeholder there is not rewritten. No valid statement starts that way, so the server
    /// rejects it either way;</item>
    /// <item>a doubled quote inside <c>E'...'</c> - Npgsql ends the string there, and can then
    /// rewrite a placeholder-like token inside what the server reads as one string literal.
    /// Valid SQL, silently changed.</item>
    /// </list>
    /// </summary>
    NpgsqlMisparse,
    /// <summary>
    /// A list placeholder in a form the <c>in @ids</c> rewrite does not handle: Dapper's
    /// <c>in @ids unknown</c> suffix.
    /// </summary>
    UnsupportedListSyntax,
    /// <summary>
    /// Dapper's pseudo-positional <c>?name?</c> or literal <c>{=name}</c>: today's path handles
    /// those (or not) as it always has, and the rewrite would otherwise copy them into the SQL.
    /// </summary>
    DapperTokens,
}

/// <summary>
/// Rewrites SQL with named placeholders into what Npgsql's own parser would send: <c>@x</c> and
/// <c>:x</c> become <c>$n</c>, and semicolon-separated statements are split. See
/// notes/postgresql.md; the contract is <b>equivalence with Npgsql</b>, which the differential
/// tests check against Npgsql's parser directly, and anything uncertain declines.
/// </summary>
/// <remarks>
/// The bound names are the members Dapper decided to add as parameters. As in Npgsql, a
/// placeholder that names none of them is left as written: it may not be a placeholder at all
/// (<c>a[1:2]</c>, for example).
/// <para>
/// List members (<paramref name="expandable"/>) bind as one array parameter, as Dapper does on
/// Npgsql. Since <c>in $1</c> is not valid SQL, a list placeholder directly after <c>in</c>
/// becomes <c>= any($n)</c>, and after <c>not in</c>, <c>&lt;&gt; all($n)</c>; this is the one place
/// the rewrite departs from Npgsql's own, where Npgsql's would fail. Elsewhere (<c>= any(@ids)</c>)
/// a list placeholder is an ordinary <c>$n</c>.
/// </para>
/// </remarks>
internal static class NpgsqlRewriter
{
    public static bool TryRewrite(string sql, IReadOnlyList<string> boundNames,
        out EquatableArray<RewrittenStatement> statements, out NpgsqlRewriteDecline decline)
        => TryRewrite(sql, boundNames, null, out statements, out decline);

    /// <param name="expandable">Per bound name, whether it is a list member; <c>null</c> for none.</param>
    public static bool TryRewrite(string sql, IReadOnlyList<string> boundNames, IReadOnlyList<bool>? expandable,
        out EquatableArray<RewrittenStatement> statements, out NpgsqlRewriteDecline decline)
    {
        statements = default;
        if (sql is null) throw new ArgumentNullException(nameof(sql));
        if (boundNames is null) throw new ArgumentNullException(nameof(boundNames));

        var lookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < boundNames.Count; i++)
        {
            var name = TrimPrefix(boundNames[i]);
            if (lookup.ContainsKey(name))
            {
                decline = NpgsqlRewriteDecline.AmbiguousNames;
                return false;
            }
            lookup.Add(name, i);
        }

        var tokens = SqlTokenizer.Tokenize(sql, SqlDialect.PostgreSql);
        var result = new List<RewrittenStatement>();
        var text = new StringBuilder();
        var order = new List<int>();
        var indexInStatement = new Dictionary<int, int>(); // bound index -> $k
        int depth = 0;
        bool haveNative = false, haveNamed = false;
        int statementStart = 0; // index of the first token of the current statement
        var outputAt = new int[tokens.Count]; // where each token's output starts in text

        for (int t = 0; t < tokens.Count; t++)
        {
            var token = tokens[t];
            outputAt[t] = text.Length;
            if (token.Unterminated)
            {
                decline = NpgsqlRewriteDecline.Unterminated;
                return false;
            }
            switch (token.Kind)
            {
                case SqlTokenKind.OpenParen:
                    depth++;
                    break;
                case SqlTokenKind.CloseParen:
                    if (--depth < 0)
                    {
                        decline = NpgsqlRewriteDecline.UnbalancedParentheses;
                        return false;
                    }
                    break;
                case SqlTokenKind.PositionalParameter:
                    haveNative = true;
                    break;
                case SqlTokenKind.PseudoPositionalParameter or SqlTokenKind.LiteralToken:
                    decline = NpgsqlRewriteDecline.DapperTokens;
                    return false;
                case SqlTokenKind.EscapeString when sql.IndexOf("''", token.Start + 1, token.Length - 2, StringComparison.Ordinal) >= 0:
                    decline = NpgsqlRewriteDecline.NpgsqlMisparse;
                    return false;
                case SqlTokenKind.String or SqlTokenKind.EscapeString when HasFragileBackslash(sql, token):
                    decline = NpgsqlRewriteDecline.BackslashInString;
                    return false;
                case SqlTokenKind.NamedParameter when lookup.TryGetValue(token.GetParameterName(sql), out var bound):
                    haveNamed = true;
                    if (!indexInStatement.TryGetValue(bound, out var k))
                    {
                        order.Add(bound);
                        k = indexInStatement[bound] = order.Count;
                    }
                    if (expandable is not null && expandable[bound] && IsAfterIn(sql, tokens, t, statementStart, out var from, out var negated))
                    {
                        if (NextSignificant(tokens, t) is int next && tokens[next].Kind == SqlTokenKind.Word
                            && string.Equals(sql.Substring(tokens[next].Start, tokens[next].Length), "unknown", StringComparison.OrdinalIgnoreCase))
                        {
                            decline = NpgsqlRewriteDecline.UnsupportedListSyntax;
                            return false;
                        }
                        text.Length = outputAt[from]; // drop "in" / "not in", and anything between
                        text.Append(negated ? "<> all($" : "= any($").Append(k).Append(')');
                        continue;
                    }
                    text.Append('$').Append(k);
                    continue; // replaced; do not copy the original text
                case SqlTokenKind.Semicolon when depth == 0:
                    if (t == statementStart)
                    {
                        decline = NpgsqlRewriteDecline.EmptyStatement;
                        return false;
                    }
                    result.Add(new RewrittenStatement(text.ToString(), new EquatableArray<int>(order.ToArray())));
                    text.Clear();
                    order.Clear();
                    indexInStatement.Clear();
                    // Npgsql skips whitespace (only) after a separator; what follows, if anything,
                    // starts the next statement - even if it is only a comment
                    t++;
                    if (t < tokens.Count && tokens[t].Kind == SqlTokenKind.Whitespace) t++;
                    statementStart = t;
                    if (t < tokens.Count && StartsLikeNpgsqlMisreads(sql, tokens[t].Start))
                    {
                        decline = NpgsqlRewriteDecline.NpgsqlMisparse;
                        return false;
                    }
                    t--; // the loop increments
                    continue;
            }
            text.Append(sql, token.Start, token.Length);
        }
        if (statementStart < tokens.Count)
        {
            result.Add(new RewrittenStatement(text.ToString(), new EquatableArray<int>(order.ToArray())));
        }
        if (haveNative && haveNamed)
        {
            decline = NpgsqlRewriteDecline.MixedPlaceholders;
            return false;
        }

        statements = new EquatableArray<RewrittenStatement>(result.ToArray());
        decline = NpgsqlRewriteDecline.None;
        return true;
    }

    /// <summary>Whether token <paramref name="t"/> directly follows <c>in</c> or <c>not in</c>, comments aside.</summary>
    private static bool IsAfterIn(string sql, List<SqlToken> tokens, int t, int statementStart, out int from, out bool negated)
    {
        negated = false;
        from = PreviousSignificant(tokens, t, statementStart);
        if (from < 0 || !IsWord(sql, tokens[from], "in")) return false;
        var before = PreviousSignificant(tokens, from, statementStart);
        if (before >= 0 && IsWord(sql, tokens[before], "not"))
        {
            negated = true;
            from = before;
        }
        return true;

        static bool IsWord(string sql, SqlToken token, string word)
            => token.Kind == SqlTokenKind.Word && token.Length == word.Length
            && string.Compare(sql, token.Start, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) == 0;
    }

    private static int PreviousSignificant(List<SqlToken> tokens, int t, int statementStart)
    {
        while (--t >= statementStart)
        {
            if (!IsTrivia(tokens[t].Kind)) return t;
        }
        return -1;
    }

    private static int? NextSignificant(List<SqlToken> tokens, int t)
    {
        while (++t < tokens.Count)
        {
            if (!IsTrivia(tokens[t].Kind)) return t;
        }
        return null;
    }

    private static bool IsTrivia(SqlTokenKind kind)
        => kind is SqlTokenKind.Whitespace or SqlTokenKind.LineComment or SqlTokenKind.BlockComment;

    private static bool StartsLikeNpgsqlMisreads(string sql, int index)
    {
        char c = sql[index];
        return c is '@' or ':' or '$'
            || ((c | 0x20) == 'e' && index + 1 < sql.Length && sql[index + 1] == '\'');
    }

    private static string TrimPrefix(string name)
        => name.Length > 0 && (name[0] == '@' || name[0] == ':') ? name.Substring(1) : name;

    /// <summary>
    /// A backslash only matters in an escape string. Two things decide that, and we can only
    /// be sure of one:
    /// <list type="bullet">
    /// <item>a <b>plain</b> <c>'...'</c> string is an escape string when the server runs with
    /// <c>standard_conforming_strings=off</c>, which Npgsql learns at runtime and we cannot
    /// see at build time - so a plain string containing a backslash always declines;</item>
    /// <item>an <c>E'...'</c> string is an escape string whatever the setting, so it is safe
    /// provided we and Npgsql agree it <i>is</i> one: a standalone <c>E'</c> after whitespace
    /// or punctuation, or the tokenizer's Npgsql continuation rule. Other spellings decline.</item>
    /// </list>
    /// </summary>
    private static bool HasFragileBackslash(string sql, SqlToken token)
    {
        if (sql.IndexOf('\\', token.Start, token.Length) < 0) return false;
        if (token.Kind == SqlTokenKind.String) return true;

        char prev = token.Start > 0 ? sql[token.Start - 1] : '\0';
        if ((prev | 0x20) != 'e') return false; // a continuation, found by the tokenizer's Npgsql rule
        char before = token.Start > 1 ? sql[token.Start - 2] : '\0';
        return !(before == '\0' || char.IsWhiteSpace(before) || "(),=<>+-*/|;".IndexOf(before) >= 0);
    }
}
