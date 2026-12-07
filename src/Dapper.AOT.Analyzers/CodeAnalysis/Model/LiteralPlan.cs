using Dapper.SqlAnalysis.Lexing;
using System;
using System.Collections.Generic;

namespace Dapper.CodeAnalysis.Model;

/// <summary>
/// Dapper's literal injection (<c>{=name}</c>) for one call-site; part of the factory identity,
/// since the factory writes the command text.
/// </summary>
/// <remarks>
/// For constant SQL the text is split at build time: <see cref="Segments"/> has one more entry
/// than <see cref="Members"/>, and the factory writes <c>string.Concat(seg0, value0, seg1, ...)</c>.
/// Otherwise (<see cref="IsDeferred"/>) the factory finds the tokens at run time, in the dialect
/// <see cref="Syntax"/> names, and formats the members that could be injected.
/// </remarks>
internal sealed class LiteralPlan : IEquatable<LiteralPlan>
{
    private LiteralPlan(EquatableArray<string> segments, EquatableArray<string> members, int syntax)
    {
        Segments = segments;
        Members = members;
        Syntax = syntax;
    }

    public EquatableArray<string> Segments { get; }
    /// <summary>The member (code name) injected after each segment but the last.</summary>
    public EquatableArray<string> Members { get; }
    /// <summary>The <c>SqlSyntax</c> value used to find the tokens at run time.</summary>
    public int Syntax { get; }
    public bool IsDeferred => Segments.IsDefault;

    public static LiteralPlan Deferred(int syntax) => new(default, default, syntax);

    /// <summary>
    /// The plan for constant SQL, or <see langword="null"/> when no <c>{=name}</c> token names a
    /// member (as in vanilla Dapper, a token naming no member is left as written).
    /// </summary>
    public static LiteralPlan? Create(string sql, SqlDialect dialect, ParamPlan? parameters)
    {
        var tokens = SqlLiteralTokens.Find(sql, dialect);
        if (tokens is null || parameters is null) return null;
        List<string>? segments = null, members = null;
        int copied = 0;
        foreach (var token in tokens)
        {
            if (FindMember(parameters, sql.Substring(token.Start + 2, token.Length - 3)) is not { } member) continue;
            (segments ??= []).Add(sql.Substring(copied, token.Start - copied));
            (members ??= []).Add(member);
            copied = token.End;
        }
        if (segments is null) return null;
        segments.Add(sql.Substring(copied));
        return new(new(segments.ToArray()), new(members!.ToArray()), 0);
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
        && Segments.Equals(other.Segments) && Members.Equals(other.Members);
    public override bool Equals(object? obj) => Equals(obj as LiteralPlan);
    public override int GetHashCode() => (Segments.GetHashCode() * -47) + Syntax;
}
