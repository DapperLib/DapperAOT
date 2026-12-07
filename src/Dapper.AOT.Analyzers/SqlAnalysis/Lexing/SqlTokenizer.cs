using System;
using System.Collections.Generic;

namespace Dapper.SqlAnalysis.Lexing;

internal enum SqlTokenKind : byte
{
    Whitespace,
    LineComment,
    BlockComment,
    /// <summary><c>'...'</c></summary>
    String,
    /// <summary><c>E'...'</c>: only the quoted part; the <c>E</c> belongs to the preceding token.</summary>
    EscapeString,
    /// <summary><c>$tag$...$tag$</c></summary>
    DollarString,
    /// <summary><c>"..."</c>, <c>[...]</c> or <c>`...`</c></summary>
    QuotedIdentifier,
    Word,
    Number,
    /// <summary><c>@name</c> or <c>:name</c>, prefix included.</summary>
    NamedParameter,
    /// <summary><c>$1</c>, <c>?</c> or <c>?1</c>.</summary>
    PositionalParameter,
    OpenParen,
    CloseParen,
    Semicolon,
    /// <summary>Any other single character.</summary>
    Symbol,
}

internal readonly struct SqlToken : IEquatable<SqlToken>
{
    public SqlToken(SqlTokenKind kind, int start, int length, bool unterminated = false)
    {
        Kind = kind;
        Start = start;
        Length = length;
        Unterminated = unterminated;
    }

    public SqlTokenKind Kind { get; }
    public int Start { get; }
    public int Length { get; }
    public int End => Start + Length;
    /// <summary>A string, quoted identifier or comment that ran off the end of the text.</summary>
    public bool Unterminated { get; }

    public string GetText(string sql) => sql.Substring(Start, Length);

    /// <summary>For a <see cref="SqlTokenKind.NamedParameter"/>, the name without its prefix.</summary>
    public string GetParameterName(string sql) => sql.Substring(Start + 1, Length - 1);

    public bool Equals(SqlToken other) => Kind == other.Kind && Start == other.Start
        && Length == other.Length && Unterminated == other.Unterminated;
    public override bool Equals(object? obj) => obj is SqlToken other && Equals(other);
    public override int GetHashCode() => (Start * 31 + Length) * 31 + (int)Kind;
    public override string ToString() => $"{Kind}@{Start}+{Length}{(Unterminated ? "!" : "")}";
}

/// <summary>
/// A lexer shared between SQL dialects, with <see cref="SqlDialect"/> switching the differences.
/// It does not parse: it finds the boundaries that matter for rewriting and shallow analysis -
/// strings, comments, quoted identifiers, placeholders, parentheses and statement separators.
/// Every character of the input belongs to exactly one token, so the tokens round-trip.
/// </summary>
internal static class SqlTokenizer
{
    public static List<SqlToken> Tokenize(string sql, SqlDialect dialect)
    {
        if (sql is null) throw new ArgumentNullException(nameof(sql));
        if (dialect is null) throw new ArgumentNullException(nameof(dialect));

        var tokens = new List<SqlToken>(); // read-only once returned: a plain list keeps the file free of System.Collections.Immutable
        int i = 0, end = sql.Length;
        int escapedQuoteAt = -1; // where an E'...' string continues across a newline
        SqlTokenKind previousKind = SqlTokenKind.Whitespace;
        bool havePrevious = false;
        // a quoted run is a token of its own, so nothing "precedes" the character after it:
        // in "$q$..$q$$t$" the second '$' is not inside an identifier, and opens a dollar quote
        int afterQuotedAt = -1;

        while (i < end)
        {
            int start = i;
            char c = sql[i];
            SqlTokenKind kind;
            bool unterminated = false;

            if (char.IsWhiteSpace(c))
            {
                while (++i < end && char.IsWhiteSpace(sql[i])) { }
                kind = SqlTokenKind.Whitespace;
            }
            else if (c == '-' && Peek(sql, i + 1) == '-'
                || c == '#' && dialect.Has(SqlLexFeatures.HashLineComments))
            {
                i = SkipToEndOfLine(sql, i);
                kind = SqlTokenKind.LineComment;
            }
            else if (c == '/' && Peek(sql, i + 1) == '*')
            {
                i = SkipBlockComment(sql, i, dialect.Has(SqlLexFeatures.NestedBlockComments), out unterminated);
                kind = SqlTokenKind.BlockComment;
            }
            else if (c == '\'')
            {
                if (dialect.Has(SqlLexFeatures.EscapeStrings)
                    && (i == escapedQuoteAt || IsEscapeStringStart(sql, i, havePrevious ? previousKind : SqlTokenKind.Whitespace, afterQuotedAt)))
                {
                    i = SkipEscapeString(sql, i, out unterminated);
                    kind = SqlTokenKind.EscapeString;
                    if (!unterminated) escapedQuoteAt = FindEscapedContinuation(sql, i);
                }
                else
                {
                    i = SkipQuoted(sql, i, '\'', dialect.Has(SqlLexFeatures.BackslashEscapes), out unterminated);
                    kind = SqlTokenKind.String;
                }
            }
            else if (c == '"')
            {
                i = SkipQuoted(sql, i, '"', false, out unterminated);
                kind = SqlTokenKind.QuotedIdentifier;
            }
            else if (c == '[' && dialect.Has(SqlLexFeatures.BracketIdentifiers))
            {
                i = SkipQuoted(sql, i, ']', false, out unterminated);
                kind = SqlTokenKind.QuotedIdentifier;
            }
            else if (c == '`' && dialect.Has(SqlLexFeatures.BacktickIdentifiers))
            {
                i = SkipQuoted(sql, i, '`', false, out unterminated);
                kind = SqlTokenKind.QuotedIdentifier;
            }
            else if (c == '$' && dialect.Has(SqlLexFeatures.DollarQuotedStrings | SqlLexFeatures.DollarPositionalParameters)
                && !IsNpgsqlIdentifier(Prev(sql, i, afterQuotedAt)))
            {
                // after an identifier character, '$' is part of that identifier (or an operator)
                if (dialect.Has(SqlLexFeatures.DollarPositionalParameters) && IsAsciiDigit(Peek(sql, i + 1)))
                {
                    i += 2;
                    while (i < end && IsAsciiDigit(sql[i])) i++;
                    kind = SqlTokenKind.PositionalParameter;
                }
                else if (dialect.Has(SqlLexFeatures.DollarQuotedStrings) && TrySkipDollarString(sql, i, out var next, out unterminated))
                {
                    i = next;
                    kind = SqlTokenKind.DollarString;
                }
                else
                {
                    i++;
                    kind = SqlTokenKind.Symbol;
                }
            }
            else if (dialect.NamedParameterPrefixes.IndexOf(c) >= 0
                && Prev(sql, i, afterQuotedAt) != c // "@@x", "::x" are not placeholders
                && IsParameterNameStart(Peek(sql, i + 1), dialect))
            {
                i += 2;
                while (i < end && IsParameterNameChar(sql[i], dialect)) i++;
                kind = SqlTokenKind.NamedParameter;
            }
            else if (c == '?' && dialect.Has(SqlLexFeatures.QuestionPositionalParameters))
            {
                i++;
                while (i < end && IsAsciiDigit(sql[i])) i++;
                kind = SqlTokenKind.PositionalParameter;
            }
            else if (IsAsciiDigit(c))
            {
                while (++i < end && (IsAsciiDigit(sql[i]) || sql[i] == '.')) { }
                kind = SqlTokenKind.Number;
            }
            else if (IsWordStart(c))
            {
                while (++i < end && IsWordChar(sql[i])) { }
                kind = SqlTokenKind.Word;
            }
            else
            {
                i++;
                kind = c switch
                {
                    '(' => SqlTokenKind.OpenParen,
                    ')' => SqlTokenKind.CloseParen,
                    ';' => SqlTokenKind.Semicolon,
                    _ => SqlTokenKind.Symbol,
                };
            }

            tokens.Add(new SqlToken(kind, start, i - start, unterminated));
            previousKind = kind;
            havePrevious = true;
            if (kind is SqlTokenKind.String or SqlTokenKind.EscapeString or SqlTokenKind.DollarString
                or SqlTokenKind.QuotedIdentifier)
            {
                afterQuotedAt = i;
            }
        }
        return tokens;
    }

    private static char Peek(string sql, int index)
        => index >= 0 && index < sql.Length ? sql[index] : '\0';

    /// <summary>
    /// The character that lexically precedes <paramref name="index"/>: the one before it,
    /// except that nothing precedes the character straight after a quoted run.
    /// </summary>
    private static char Prev(string sql, int index, int afterQuotedAt)
        => index == afterQuotedAt ? '\0' : Peek(sql, index - 1);

    private static int SkipToEndOfLine(string sql, int i)
    {
        while (i < sql.Length && sql[i] != '\r' && sql[i] != '\n') i++;
        return i;
    }

    private static int SkipBlockComment(string sql, int i, bool nested, out bool unterminated)
    {
        int depth = 1;
        i += 2;
        while (i < sql.Length)
        {
            char c = sql[i];
            if (c == '*' && Peek(sql, i + 1) == '/')
            {
                i += 2;
                if (--depth == 0)
                {
                    unterminated = false;
                    return i;
                }
            }
            else if (nested && c == '/' && Peek(sql, i + 1) == '*')
            {
                depth++;
                i += 2;
            }
            else
            {
                i++;
            }
        }
        unterminated = true;
        return i;
    }

    /// <summary>
    /// Skips a quoted run. A doubled closing quote is an escaped quote and continues the run;
    /// note Npgsql treats <c>'it''s'</c> as two adjacent strings, which has the same extent.
    /// </summary>
    private static int SkipQuoted(string sql, int i, char close, bool backslashEscapes, out bool unterminated)
    {
        i++;
        while (i < sql.Length)
        {
            char c = sql[i++];
            if (backslashEscapes && c == '\\')
            {
                i++;
            }
            else if (c == close)
            {
                if (Peek(sql, i) == close)
                {
                    i++;
                    continue;
                }
                unterminated = false;
                return i;
            }
        }
        unterminated = true;
        return sql.Length;
    }

    /// <summary>
    /// <c>E'...'</c>: backslash escapes the next character, and a doubled quote is an escaped
    /// quote, as the server reads it. (Npgsql 8-10 instead ends the string at a doubled quote;
    /// that is a known misparse, and the rewriter declines it rather than copy it.)
    /// </summary>
    private static int SkipEscapeString(string sql, int i, out bool unterminated)
    {
        i++;
        while (i < sql.Length)
        {
            char c = sql[i++];
            if (c == '\\')
            {
                if (i >= sql.Length) break;
                i++;
            }
            else if (c == '\'')
            {
                if (Peek(sql, i) == '\'')
                {
                    i++;
                    continue;
                }
                unterminated = false;
                return i;
            }
        }
        unterminated = true;
        return sql.Length;
    }

    /// <summary>
    /// Whether the quote at <paramref name="i"/> opens an escape string: an <c>e</c> or <c>E</c>
    /// not preceded by an ASCII letter, read as ordinary text rather than as part of a
    /// placeholder name or a would-be dollar-quote tag. That is Npgsql's rule; the server's
    /// differs in corners such as <c>_e'...'</c>. The classification only matters when the string
    /// holds a backslash, and the rewriter declines all but the spellings both agree on.
    /// </summary>
    private static bool IsEscapeStringStart(string sql, int i, SqlTokenKind previousKind, int afterQuotedAt)
    {
        if ((Peek(sql, i - 1) | 0x20) != 'e') return false;
        if (previousKind == SqlTokenKind.NamedParameter) return false;
        char before = Prev(sql, i - 1, afterQuotedAt);
        if (IsAsciiLetter(before)) return false;
        if (before == '$' && !IsNpgsqlIdentifier(Prev(sql, i - 2, afterQuotedAt)))
        {
            // Npgsql read "$e" as the start of a dollar-quote tag, which "'" then abandoned
            return false;
        }
        return true;
    }

    /// <summary>
    /// String continuation: after an escape string, a quote reached across whitespace that
    /// includes a newline (and optionally <c>--</c> comments) continues it, still escaped. This
    /// is the server's rule, and Npgsql's. Returns the index of that quote, or -1.
    /// </summary>
    private static int FindEscapedContinuation(string sql, int i)
    {
        // same-line whitespace first; a newline moves to the second state
        while (i < sql.Length)
        {
            char c = sql[i];
            if (c == '\r' || c == '\n') break;
            if (c == ' ' || c == '\t' || c == '\f')
            {
                i++;
                continue;
            }
            return -1;
        }
        while (i < sql.Length)
        {
            char c = sql[i];
            switch (c)
            {
                case '\'':
                    return i;
                case ' ' or '\t' or '\n' or '\r' or '\f':
                    i++;
                    continue;
                case '-' when Peek(sql, i + 1) == '-':
                    i = SkipToEndOfLine(sql, i);
                    continue;
                default:
                    return -1;
            }
        }
        return -1;
    }

    private static bool TrySkipDollarString(string sql, int i, out int next, out bool unterminated)
    {
        // i is at '$'; the tag is empty or [A-Za-z_\x80-\xFF][A-Za-z0-9_\x80-\xFF]*
        int tagEnd = i + 1;
        if (Peek(sql, tagEnd) != '$')
        {
            if (!IsNpgsqlIdentifierStart(Peek(sql, tagEnd)))
            {
                next = i;
                unterminated = false;
                return false;
            }
            tagEnd++;
            while (tagEnd < sql.Length && IsNpgsqlDollarTagChar(sql[tagEnd])) tagEnd++;
            if (Peek(sql, tagEnd) != '$')
            {
                next = i;
                unterminated = false;
                return false;
            }
        }
        string tag = sql.Substring(i, tagEnd - i + 1); // "$tag$"
        int close = sql.IndexOf(tag, tagEnd + 1, StringComparison.Ordinal);
        if (close < 0)
        {
            next = sql.Length;
            unterminated = true;
            return true;
        }
        next = close + tag.Length;
        unterminated = false;
        return true;
    }

    private static bool IsParameterNameStart(char c, SqlDialect dialect)
        => dialect.Has(SqlLexFeatures.NpgsqlParameterNames)
            ? IsNpgsqlParameterNameChar(c)
            : char.IsLetter(c) || c == '_';

    private static bool IsParameterNameChar(char c, SqlDialect dialect)
        => dialect.Has(SqlLexFeatures.NpgsqlParameterNames)
            ? IsNpgsqlParameterNameChar(c)
            : char.IsLetterOrDigit(c) || c == '_';

    private static bool IsWordStart(char c) => char.IsLetter(c) || c == '_';
    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';

    internal static bool IsAsciiLetter(char c) => (uint)((c | 0x20) - 'a') <= 'z' - 'a';
    internal static bool IsAsciiDigit(char c) => (uint)(c - '0') <= 9;

    // the predicates below are Npgsql's own (SqlQueryParser). Where they differ from the
    // server's lexer the differences only affect SQL the rewriter declines, or that the server
    // rejects; they are kept so that the differential tests compare like with like
    private static bool IsNpgsqlIdentifierStart(char c)
        => IsAsciiLetter(c) || c == '_' || (uint)(c - 128) <= 127u;
    private static bool IsNpgsqlDollarTagChar(char c)
        => IsAsciiLetter(c) || IsAsciiDigit(c) || c == '_' || (uint)(c - 128) <= 127u;
    private static bool IsNpgsqlIdentifier(char c)
        => IsAsciiLetter(c) || IsAsciiDigit(c) || c == '_' || c == '$' || (uint)(c - 128) <= 127u;
    private static bool IsNpgsqlParameterNameChar(char c)
        => char.IsLetterOrDigit(c) || c == '_' || c == '.';
}
