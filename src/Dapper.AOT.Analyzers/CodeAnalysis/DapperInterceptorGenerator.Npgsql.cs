using Dapper.CodeAnalysis.Model;
using Dapper.Internal;
using Dapper.SqlAnalysis.Lexing;
using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Data;

namespace Dapper.CodeAnalysis;

// Build-time Npgsql rewriting (notes/postgresql.md, phase 1): for a call-site that reaches
// Npgsql, emit the SQL already in PostgreSQL's native $n form with unnamed parameters, which
// Npgsql sends as-is instead of parsing and rewriting it on every execution.
//
// Generated code picks the form at runtime, by one test - is the command an NpgsqlCommand? -
// made identically for the text and the parameter names: the native form when it is, and
// exactly today's named form otherwise. So other providers, and wrapped Npgsql connections
// (whose commands are the wrapper's, and still reach Npgsql's parser as named), are unaffected.
public sealed partial class DapperInterceptorGenerator
{
    internal const string NpgsqlCommandType = "global::Npgsql.NpgsqlCommand";

    /// <summary>
    /// After <c>base.GetCommand</c>: the parameters are already added, unnamed iff the command
    /// is Npgsql's, so the text follows the same test.
    /// </summary>
    private static void WritePositionalSwitch(CodeWriter sb)
        => sb.NewLine().Append("if (cmd is ").Append(NpgsqlCommandType).Append(") cmd.CommandText = PositionalSql;");

    /// <summary>
    /// Raw-SQL mode for unnamed parameters arrived with batching in Npgsql 6.0, so the batch
    /// type is the marker; detected by symbol, never by package version.
    /// </summary>
    private static bool SupportsNpgsqlRewrite(Compilation compilation)
        => compilation.GetTypeByMetadataName("Npgsql.NpgsqlConnection") is not null
        && compilation.GetTypeByMetadataName("Npgsql.NpgsqlCommand") is not null
        && compilation.GetTypeByMetadataName("Npgsql.NpgsqlBatch") is not null;

    /// <summary>
    /// The call-site's SQL in native form, or <c>null</c> to leave it exactly as today.
    /// Anything this slice does not handle declines; declining is always safe.
    /// </summary>
    internal static string? TryGetPositionalSql(SuccessSourceState op, InterceptorEnvironment environment)
    {
        if (!environment.NpgsqlRewrite) return null;

        var flags = op.Flags;
        if (string.IsNullOrWhiteSpace(op.Sql)
            || !flags.HasAny(OperationFlags.Text) // stored procedures etc: Npgsql's own business
            || !flags.HasAny(OperationFlags.HasParameters)
            // a cached command is re-pointed at the original text on reuse, and a located one
            // carries a "-- path#line" prefix; both are follow-ups, not this slice
            || flags.HasAny(OperationFlags.CacheCommand | OperationFlags.IncludeLocation | OperationFlags.GetRowParser))
        {
            return null;
        }
        if (op.ParameterPlan is not { IsCollection: false, IsDynamicBag: false } plan) return null; // multi-exec goes via batches: phase 2

        var map = op.ParameterMap;
        if (string.IsNullOrWhiteSpace(map) || map == "?") return null;

        var boundNames = GetBoundNames(plan, map);
        if (boundNames is null || boundNames.Count == 0) return null;

        return NpgsqlRewriter.TryRewriteInBoundOrder(op.Sql!, boundNames, out var text, out _) ? text : null;
    }

    /// <summary>
    /// The parameter names the factory adds, in the order it adds them - which must mirror
    /// <see cref="WriteArgs"/> in <see cref="WriteArgsMode.Add"/> exactly, because <c>$k</c>
    /// means "the k-th parameter". <c>null</c> when a member is not yet supported.
    /// </summary>
    private static List<string>? GetBoundNames(ParamPlan plan, string map)
    {
        var names = new List<string>();
        foreach (var member in plan.Members)
        {
            if (!member.IsMapped || member.IsCancellation || member.IsRowCount) continue;
            if (!SqlTools.IncludeParameter(map, member.CodeName, out var test)) continue;

            if (test // decided per execution
                || member.IsExpandable || member.IsCustom // self-binding: arrays come later
                || member.Direction != ParameterDirection.Input) // positional mode forbids output parameters
            {
                return null;
            }
            names.Add(member.DbName);
        }
        return names;
    }
}
