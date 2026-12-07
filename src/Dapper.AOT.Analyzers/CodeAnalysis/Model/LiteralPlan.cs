using Dapper.SqlAnalysis.Lexing;
using System;
using System.Collections.Generic;

namespace Dapper.CodeAnalysis.Model;

/// <summary>
/// The command text the factory writes for one call-site: Dapper's literal injection
/// (<c>{=name}</c>) and, for constant SQL, its pseudo-positional parameters (<c>?name?</c>).
/// Part of the factory identity, since the factory writes the command text.
/// </summary>
/// <remarks>
/// For constant SQL the text is split at build time: <see cref="Segments"/> has one more entry
/// than <see cref="Members"/>, and the factory writes <c>string.Concat(seg0, value0, seg1, ...)</c>.
/// Otherwise (<see cref="IsDeferred"/>) the factory finds the tokens at run time, in the dialect
/// <see cref="Syntax"/> names, and formats the members that could be injected.
/// <para>
/// Pseudo-positional parameters (constant SQL only): each <c>?name?</c> naming a parameter is
/// already <c>?</c> in <see cref="Segments"/>, and <see cref="Positional"/> lists the members in
/// the order they appear; the factory adds exactly those parameters, in that order, as vanilla's
/// <c>PassByPosition</c> leaves them.
/// </para>
/// </remarks>
internal sealed class LiteralPlan : IEquatable<LiteralPlan>
{
    private LiteralPlan(EquatableArray<string> segments, EquatableArray<string> members, int syntax, EquatableArray<string> positional = default,
        bool deferredLiterals = false, bool deferredPositional = false)
    {
        DeferredLiterals = deferredLiterals;
        DeferredPositional = deferredPositional;
        Segments = segments;
        Members = members;
        Syntax = syntax;
        Positional = positional;
    }

    public EquatableArray<string> Segments { get; }
    /// <summary>The member (code name) injected after each segment but the last.</summary>
    public EquatableArray<string> Members { get; }
    /// <summary>The <c>SqlSyntax</c> value used to find the tokens at run time.</summary>
    public int Syntax { get; }
    public bool IsDeferred => Segments.IsDefault;
    /// <summary>The members (code names) bound by position, in order; default if the parameters are named.</summary>
    public EquatableArray<string> Positional { get; }
    public bool IsPositional => !Positional.IsEmpty;
    /// <summary>Whether the text depends on the arguments (it has literals), rather than being fixed.</summary>
    public bool VariesByArgs => IsDeferred || !Members.IsEmpty;

    /// <summary>Deferred: whether the factory finds and formats <c>{=name}</c> tokens at run time.</summary>
    public bool DeferredLiterals { get; }
    /// <summary>Deferred: whether the factory finds <c>?name?</c> tokens at run time, and passes by position.</summary>
    public bool DeferredPositional { get; }

    /// <summary>The plan for SQL known only at run time; <see langword="null"/> if there is nothing to look for.</summary>
    public static LiteralPlan? Deferred(int syntax, bool literals, bool positional)
        => literals || positional ? new(default, default, syntax, default, literals, positional) : null;

    /// <summary>
    /// The plan for constant SQL, or <see langword="null"/> when no <c>{=name}</c> token names a
    /// member (as in vanilla Dapper, a token naming no member is left as written).
    /// </summary>
    public static LiteralPlan? Create(string sql, SqlDialect dialect, ParamPlan? parameters)
        => Create(sql, dialect, parameters, out _);

    /// <summary>
    /// As <see cref="Create(string, SqlDialect, ParamPlan?)"/>, also rewriting pseudo-positional
    /// parameters; <paramref name="declined"/> when the SQL uses them in a way only vanilla's
    /// run-time handling gets right (see <see cref="TryPositional"/>).
    /// </summary>
    public static LiteralPlan? Create(string sql, SqlDialect dialect, ParamPlan? parameters, out bool declined)
    {
        declined = false;
        if (parameters is null) return null;
        var positional = TryPositional(ref sql, dialect, parameters, out declined);
        if (declined) return null;

        var tokens = SqlLiteralTokens.Find(sql, dialect);
        if (tokens is null)
        {
            return positional is null ? null : new(new([sql]), new([]), 0, new(positional.ToArray()));
        }
        List<string>? segments = null, members = null;
        int copied = 0;
        foreach (var token in tokens)
        {
            if (FindMember(parameters, sql.Substring(token.Start + 2, token.Length - 3)) is not { } member) continue;
            (segments ??= []).Add(sql.Substring(copied, token.Start - copied));
            (members ??= []).Add(member);
            copied = token.End;
        }
        if (segments is null)
        {
            return positional is null ? null : new(new([sql]), new([]), 0, new(positional.ToArray()));
        }
        segments.Add(sql.Substring(copied));
        return new(new(segments.ToArray()), new(members!.ToArray()), 0, positional is null ? default : new(positional.ToArray()));
    }

    /// <summary>
    /// Vanilla's <c>PassByPosition</c>, at build time: each <c>?name?</c> naming a parameter
    /// (ordinal, as vanilla's lookup) becomes <c>?</c>, and the parameters are those, in that
    /// order. A <c>?name?</c> naming no parameter is left as written. Declined (left to vanilla,
    /// which gets these right, or fails the same way, at run time) where the lexer cannot vouch
    /// for the SQL, a name is used twice (vanilla throws), a referenced member binds
    /// itself (a list, whose expansion vanilla renames by position, or a custom parameter), or a
    /// named reference (<c>@x</c>) to a member is mixed in (vanilla drops it).
    /// </summary>
    private static List<string>? TryPositional(ref string sql, SqlDialect dialect, ParamPlan parameters, out bool declined)
    {
        declined = false;
        if (sql.IndexOf('?') < 0) return null;
        List<string>? order = null;
        List<SqlToken>? replace = null;
        bool named = false;
        HashSet<string>? seen = null;
        var scanner = new SqlScanner(sql, dialect, skim: true);
        while (scanner.TryNext(out var token))
        {
            if (token.IsDoubtful)
            {
                // the pattern match may see a ?name? the lexer cannot place; vanilla decides
                declined = SqlPseudoPositionalTokens.FindEverywhere(sql) is not null;
                return null;
            }
            switch (token.Kind)
            {
                case SqlTokenKind.NamedParameter:
                    named |= FindParameter(parameters, token.GetParameterName(sql), StringComparison.OrdinalIgnoreCase) is not null;
                    break;
                case SqlTokenKind.PseudoPositionalParameter:
                    var name = token.GetParameterName(sql);
                    if (!(seen ??= new(StringComparer.Ordinal)).Add(name))
                    {
                        declined = true; // vanilla throws on any repeat, parameter or not
                        return null;
                    }
                    if (FindParameter(parameters, name, StringComparison.Ordinal) is not { } member) break;
                    if (member.IsExpandable || member.IsCustom)
                    {
                        declined = true;
                        return null;
                    }
                    (order ??= []).Add(member.CodeName);
                    (replace ??= []).Add(token);
                    break;
            }
        }
        if (order is null) return null;
        if (named)
        {
            declined = true;
            return null;
        }
        var sb = new System.Text.StringBuilder(sql.Length);
        int copied = 0;
        foreach (var token in replace!)
        {
            sb.Append(sql, copied, token.Start - copied).Append('?');
            copied = token.End;
        }
        sql = sb.Append(sql, copied, sql.Length - copied).ToString();
        return order;
    }

    private static ParamMember? FindParameter(ParamPlan parameters, string name, StringComparison comparison)
    {
        foreach (var member in parameters.Members)
        {
            if (member.IsMapped && !member.IsCancellation && !member.IsRowCount
                && string.Equals(member.DbName, name, comparison)) return member;
        }
        return null;
    }

    /// <summary>
    /// Whether a member can be injected: what vanilla's <c>SqlMapper.Format</c> accepts, which is
    /// value types (including enums and nullables) and lists; not strings, which it rejects.
    /// </summary>
    public static bool CanInject(in ParamMember member)
        => member.IsMapped && !member.IsCancellation && !member.IsRowCount && !member.IsCustom && !member.IsDbString
            && (member.IsValueType || member.IsExpandable);

    // vanilla matches the property name, preferring an exact match, else ignoring case
    private static string? FindMember(ParamPlan parameters, string name)
    {
        string? fallback = null;
        foreach (var member in parameters.Members)
        {
            // any member, as vanilla: one Format rejects (a string) throws at run time, as there
            if (!member.IsMapped || member.IsCancellation || member.IsRowCount) continue;
            if (string.Equals(member.CodeName, name, StringComparison.Ordinal)) return member.CodeName;
            if (fallback is null && string.Equals(member.CodeName, name, StringComparison.OrdinalIgnoreCase)) fallback = member.CodeName;
        }
        return fallback;
    }

    public bool Equals(LiteralPlan? other) => other is not null && Syntax == other.Syntax
        && Segments.Equals(other.Segments) && Members.Equals(other.Members) && Positional.Equals(other.Positional)
        && DeferredLiterals == other.DeferredLiterals && DeferredPositional == other.DeferredPositional;
    public override bool Equals(object? obj) => Equals(obj as LiteralPlan);
    public override int GetHashCode() => (Segments.GetHashCode() * -47) + Syntax;
}
