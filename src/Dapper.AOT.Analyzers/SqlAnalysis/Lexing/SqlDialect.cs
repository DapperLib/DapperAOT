using System;

namespace Dapper.SqlAnalysis.Lexing;

/// <summary>
/// Lexical features that differ between SQL dialects; the tokenizer is shared, and these
/// switch the parts that are not. See notes/postgresql.md, "how much of this is dialect-neutral".
/// </summary>
[Flags]
internal enum SqlLexFeatures
{
    None = 0,
    /// <summary><c>/* /* */ */</c> nests (PostgreSQL, T-SQL); otherwise the first <c>*/</c> closes.</summary>
    NestedBlockComments = 1 << 0,
    /// <summary><c>$tag$ ... $tag$</c> strings (PostgreSQL).</summary>
    DollarQuotedStrings = 1 << 1,
    /// <summary><c>E'...'</c> strings, in which backslash escapes (PostgreSQL).</summary>
    EscapeStrings = 1 << 2,
    /// <summary>Backslash escapes inside every <c>'...'</c> string (MySQL).</summary>
    BackslashEscapes = 1 << 3,
    /// <summary><c>[identifier]</c> (T-SQL, SQLite).</summary>
    BracketIdentifiers = 1 << 4,
    /// <summary><c>`identifier`</c> (MySQL, SQLite).</summary>
    BacktickIdentifiers = 1 << 5,
    /// <summary><c># comment</c> to end of line (MySQL).</summary>
    HashLineComments = 1 << 6,
    /// <summary><c>$1</c> positional placeholders (PostgreSQL).</summary>
    DollarPositionalParameters = 1 << 7,
    /// <summary><c>?</c> and <c>?NNN</c> positional placeholders (SQLite, ODBC-style).</summary>
    QuestionPositionalParameters = 1 << 8,
    /// <summary>
    /// Npgsql's parameter-name rule: any run of letters, digits, <c>_</c> and <c>.</c>, digits
    /// first included. Otherwise a name is a letter or <c>_</c> followed by letters, digits and <c>_</c>.
    /// </summary>
    NpgsqlParameterNames = 1 << 9,
    /// <summary>
    /// Npgsql's parser treats the first character after a top-level <c>;</c> (and whitespace)
    /// as preceded by itself, which suppresses a placeholder, escape string or dollar quote
    /// starting there. Not how the server lexes; it is how Npgsql decides what to rewrite.
    /// </summary>
    NpgsqlStatementStart = 1 << 10,
}

internal sealed class SqlDialect
{
    public string Name { get; }
    public SqlLexFeatures Features { get; }
    /// <summary>The characters that introduce a named parameter, e.g. <c>@</c> and <c>:</c>.</summary>
    public string NamedParameterPrefixes { get; }

    private SqlDialect(string name, SqlLexFeatures features, string namedParameterPrefixes)
    {
        Name = name;
        Features = features;
        NamedParameterPrefixes = namedParameterPrefixes;
    }

    public bool Has(SqlLexFeatures feature) => (Features & feature) == feature;

    public override string ToString() => Name;

    /// <summary>
    /// PostgreSQL as Npgsql sees it: where the server's lexer and Npgsql's placeholder parser
    /// disagree, this follows Npgsql, because Npgsql is what decides what reaches the server.
    /// </summary>
    public static SqlDialect PostgreSql { get; } = new(nameof(PostgreSql),
        SqlLexFeatures.NestedBlockComments | SqlLexFeatures.DollarQuotedStrings | SqlLexFeatures.EscapeStrings
        | SqlLexFeatures.DollarPositionalParameters | SqlLexFeatures.NpgsqlParameterNames
        | SqlLexFeatures.NpgsqlStatementStart, "@:");

    /// <summary>SQLite; <c>$name</c> parameters with TCL-style suffixes are not modelled.</summary>
    public static SqlDialect SQLite { get; } = new(nameof(SQLite),
        SqlLexFeatures.BracketIdentifiers | SqlLexFeatures.BacktickIdentifiers
        | SqlLexFeatures.QuestionPositionalParameters, ":@$");

    /// <summary>
    /// The conservative intersection: only what the dialects above agree on. Anything
    /// dialect-specific lexes as ordinary symbols, so nothing here is guessed.
    /// </summary>
    public static SqlDialect General { get; } = new(nameof(General), SqlLexFeatures.None, "@:");
}
