using Dapper.CodeAnalysis.Model;
using Dapper.Internal;
using Dapper.SqlAnalysis.Lexing;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Data;

namespace Dapper.CodeAnalysis;

// Build-time Npgsql rewriting (notes/postgresql.md). For a call-site that reaches Npgsql, the
// interceptor gets an arm of its own, ahead of today's code:
//
//     if (cnn is NpgsqlConnection npgsql) return NpgsqlHelpers.Execute(CommandFactoryN.CreateNpgsql(npgsql, ...));
//     return <today's call, unchanged>;
//
// CreateNpgsql (on the call-site's command factory, for the value helpers it inherits) builds
// the command directly: native $n SQL and unnamed parameters, as one NpgsqlCommand, or as an
// NpgsqlBatch with one command per statement. Npgsql sends either as-is, with no parsing or
// rewriting at runtime. NpgsqlHelpers (generated once, when used) opens, executes, reads and
// closes. Nothing in the arm goes through Command<T>, GetCommand or UnifiedCommand.
//
// The test is on the connection because the arm creates the command itself from it: a wrapped
// connection is not an NpgsqlConnection, so it takes today's path, named parameters and all.
public sealed partial class DapperInterceptorGenerator
{
    private const string NpgsqlConnectionType = "global::Npgsql.NpgsqlConnection";
    private const string NpgsqlTransactionType = "global::Npgsql.NpgsqlTransaction";
    private const string NpgsqlParameterType = "global::Npgsql.NpgsqlParameter";

    /// <summary>
    /// Raw-SQL mode for unnamed parameters arrived with batching in Npgsql 6.0, so the batch
    /// type is the marker; detected by symbol, never by package version.
    /// </summary>
    private static bool SupportsNpgsqlRewrite(Compilation compilation)
        => compilation.GetTypeByMetadataName("Npgsql.NpgsqlConnection") is not null
        && compilation.GetTypeByMetadataName("Npgsql.NpgsqlCommand") is not null
        && compilation.GetTypeByMetadataName("Npgsql.NpgsqlBatch") is not null;

    /// <summary>
    /// The call-site's statements in native form, or <c>null</c> to leave it exactly as today.
    /// Anything this slice does not handle declines; declining is always safe.
    /// </summary>
    internal static NpgsqlPlan? TryGetNpgsqlPlan(SuccessSourceState op, InterceptorEnvironment environment)
    {
        if (!environment.NpgsqlRewrite) return null;
        if (environment.BaseCommandFactoryName is not null) return null; // a custom factory may do anything in GetCommand

        var flags = op.Flags;
        if (string.IsNullOrWhiteSpace(op.Sql)
            || !flags.HasAny(OperationFlags.Text) // stored procedures etc: Npgsql's own business
            || !flags.HasAny(OperationFlags.HasParameters)
            // a located command carries a per-site "-- path#line" prefix; row parsers have no command
            || flags.HasAny(OperationFlags.IncludeLocation | OperationFlags.GetRowParser))
        {
            return null;
        }
        if (!IsSupportedNpgsqlMethod(flags, op.Method)) return null;
        if (op.AdditionalCommandState is { HasCommandProperties: true }) return null; // [CommandProperty] targets today's command
        var plan = op.ParameterPlan;
        bool multi = false;
        if (plan is { IsCollection: true })
        {
            // multi-exec: one NpgsqlBatch for the whole list, where today's path also batches
            if (!environment.NpgsqlMultiExec || !flags.HasAny(OperationFlags.Execute) || flags.HasAny(OperationFlags.Scalar)
                || plan.Element is null || plan.CastType is null
                || op.AdditionalCommandState?.BatchSize is not null // [BatchSize]: sequential or chunked, today's business
                // async: today batches only arrays; its other async overloads run one command per item
                || (flags.HasAny(OperationFlags.Async) && !plan.CastType.EndsWith("[]")))
            {
                return null;
            }
            plan = plan.Element;
            multi = true;
        }
        if (plan is not { IsCollection: false, IsDynamicBag: false }) return null;
        if (multi && FindCancellationMember(plan) is not null) return null; // a token per item: today's business

        var map = op.ParameterMap;
        if (string.IsNullOrWhiteSpace(map) || map == "?") return null;

        var members = GetBoundMembers(plan, map);
        if (members is null || members.Count == 0) return null;

        var names = new string[members.Count];
        var expandable = new bool[members.Count];
        for (int i = 0; i < names.Length; i++)
        {
            names[i] = members[i].DbName;
            expandable[i] = members[i].IsExpandable;
        }
        if (!NpgsqlRewriter.TryRewrite(op.Sql!, names, expandable, out var statements, out _) || statements.IsEmpty) return null;
        return new NpgsqlPlan(statements, multi);
    }

    private static bool IsSupportedNpgsqlMethod(OperationFlags flags, InterceptedMethod method)
    {
        foreach (var p in method.Parameters)
        {
            if (p.Name == "concreteType") return false; // Type-based APIs: not yet
        }
        if (flags.HasAny(OperationFlags.Execute)) return true;
        if (flags.HasAny(OperationFlags.Query))
        {
            // single rows, and lists: buffered, unbuffered, or "either" (a non-constant buffered
            // argument, flagged as neither)
            return true;
        }
        return false;
    }

    /// <summary>
    /// The members the call-site binds, in plan order: the indices the rewritten statements
    /// refer to. <c>null</c> when a member is not yet supported.
    /// </summary>
    private static List<ParamMember>? GetBoundMembers(ParamPlan plan, string map)
    {
        var members = new List<ParamMember>();
        foreach (var member in plan.Members)
        {
            if (!member.IsMapped) continue;
            if (member.IsCancellation) continue; // not a parameter: see GetNpgsqlCancellation
            if (member.IsRowCount)
            {
                if (plan.IsAnonymous) return null; // nothing to set
                continue; // not a parameter: see SetNpgsqlRowCount
            }
            if (!SqlTools.IncludeParameter(map, member.CodeName, out var test)) continue;

            if (test // decided per execution
                || member.IsCustom // binds itself
                || member.Direction != ParameterDirection.Input) // positional mode forbids output parameters
            {
                return null;
            }
            members.Add(member);
        }
        return members;
    }

    /// <summary>
    /// <c>CreateNpgsql</c>, on the command factory: builds the native command (or batch) with
    /// unnamed parameters, converting values exactly as the named <c>AddParameters</c> does.
    /// </summary>
    /// <summary>
    /// For a member whose value Npgsql writes natively with no conversion on our side, the type
    /// for <c>NpgsqlParameter&lt;T&gt;</c>, so the value is not boxed; otherwise null, and the
    /// parameter is built exactly as the named path builds it. Excluded: nullable values and
    /// reference types (the <c>DBNull</c> and size handling lives in <c>AsValue</c> /
    /// <c>SetValueWithDefaultSize</c>), enums, type handlers, <c>DbString</c>, non-input.
    /// </summary>
    private static string? GetNpgsqlTypedValueType(in ParamMember member, bool hasHandler)
    {
        if (hasHandler || member.IsDbString || member.Direction != System.Data.ParameterDirection.Input
            || !member.IsValueType || member.IsNullableValueType) return null;
        return member.TypeName switch
        {
            "bool" or "short" or "int" or "long" or "float" or "double" or "decimal"
                or "global::System.Guid" or "global::System.DateTime" or "global::System.DateTimeOffset"
                or "global::System.TimeSpan" => member.TypeName,
            _ => null,
        };
    }

    private static void WriteNpgsqlBuilder(in GenerateState ctx, CodeWriter sb, ParamPlan type, string map, NpgsqlPlan npgsql)
    {
        ctx.GeneratorContext.IncludeGenerationType(IncludedGeneration.NpgsqlHelpers); // the arm runs what this builds
        var members = GetBoundMembers(type, map)!;
        var statements = npgsql.Statements;
        bool multi = npgsql.IsMulti;
        bool batch = multi || statements.Length > 1;
        var declaredType = type.DeclaredType;

        sb.NewLine().Append("// Npgsql: native $n SQL, unnamed parameters; sent as-is").NewLine();
        if (multi)
        {
            // multi-exec: NpgsqlHelpers.ExecuteMulti owns the batch; each item adds its statements
            sb.Append("internal static void AddNpgsql(global::Npgsql.NpgsqlBatch batch, ").Append(declaredType).Append(" args)").Indent().NewLine();
        }
        else
        {
            sb.Append("internal static ").Append(batch ? "global::Npgsql.NpgsqlBatch" : "global::Npgsql.NpgsqlCommand")
                .Append(" CreateNpgsql(").Append(NpgsqlConnectionType).Append(" connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, ")
                .Append(declaredType).Append(" args)").Indent().NewLine();
        }

        // timeout: as the named path does today (see #229), so the two arms cannot differ.
        // Created through the connection, as the named path is: Npgsql hands back the instance
        // the connection recycled from the last one disposed, where a constructor allocates anew
        if (multi)
        {
            // created by the helper
        }
        else if (batch)
        {
            sb.Append("var batch = connection.CreateBatch();").NewLine()
                .Append("batch.Transaction = (").Append(NpgsqlTransactionType).Append("?)transaction;").NewLine()
                .Append("batch.Timeout = commandTimeout.GetValueOrDefault();").NewLine();
        }
        else
        {
            sb.Append("var cmd = connection.CreateCommand();").NewLine()
                .Append("cmd.CommandText = ").AppendVerbatimLiteral(statements[0].Text).Append(";").NewLine()
                .Append("cmd.Transaction = (").Append(NpgsqlTransactionType).Append("?)transaction;").NewLine()
                .Append("cmd.CommandTimeout = commandTimeout.GetValueOrDefault();").NewLine();
        }

        var source = "args";
        if (type.IsAnonymous)
        {
            sb.Append("var typed = Cast(args, ").Append(type.ShapeLambda).Append("); // expected shape").NewLine();
            source = "typed";
        }

        // one parameter per referenced member, built once; a statement after the first that
        // needs it again gets a clone, since a parameter belongs to one collection
        var used = new bool[members.Count];
        foreach (var statement in statements)
        {
            foreach (var index in statement.Parameters) used[index] = true;
        }
        var flags = WriteArgsFlags.None; // prepare etc: not applicable here
        for (int i = 0; i < members.Count; i++)
        {
            if (!used[i]) continue; // bound, but never referenced: Npgsql's named path drops it too
            var member = members[i];
            var hasHandler = TypeHandlerRegistration.TryFind(ctx.Environment.TypeHandlers, member.NonNullTypeName, out var handlerIndex)
                && !member.IsDbString;
            var handler = hasHandler ? ctx.GeneratorContext.UseTypeHandler(handlerIndex) : "";

            if (member.IsExpandable)
            {
                // a list: on Npgsql, Dapper binds the whole list as one array parameter
                // (SqlMapper.PackListParameters, FeatureSupport.Arrays), value as-is; so do we
                sb.Append(NpgsqlParameterType).Append(" arg").Append(i).Append(" = new ").Append(NpgsqlParameterType)
                    .Append("(); // ").Append(member.CodeName).Append(": one array parameter").NewLine()
                    .Append("arg").Append(i).Append(".Value = AsValue((object?)").Append(source).Append(".").Append(member.CodeName).Append(");").NewLine();
                continue;
            }
            var typedValue = GetNpgsqlTypedValueType(in member, hasHandler);
            sb.Append(NpgsqlParameterType).Append(" arg").Append(i).Append(";").NewLine()
                .Append("{ // ").Append(member.CodeName).Indent(false).NewLine()
                .Append("var p = new ").Append(NpgsqlParameterType);
            if (typedValue is not null) sb.Append("<").Append(typedValue).Append(">");
            sb.Append("();").NewLine();
            WriteParameterBody(in ctx, sb, in member, source, hasHandler, handler, ref flags, typedValue is not null);
            sb.Append("arg").Append(i).Append(" = p;").Outdent(false).NewLine().Append("}").NewLine();
        }

        var added = new bool[members.Count];
        if (batch)
        {
            sb.Append("global::Npgsql.NpgsqlBatchCommand cmd;").NewLine();
            for (int i = 0; i < statements.Length; i++)
            {
                var statement = statements[i];
                sb.Append("cmd = new global::Npgsql.NpgsqlBatchCommand(").AppendVerbatimLiteral(statement.Text).Append(");").NewLine();
                WriteParameterAdds(sb, statement, added);
                sb.Append("batch.BatchCommands.Add(cmd);");
                if (!multi || i != statements.Length - 1) sb.NewLine(); // multi: nothing follows the last
            }
            if (!multi) sb.Append("return batch;");
        }
        else
        {
            WriteParameterAdds(sb, statements[0], added);
            sb.Append("return cmd;");
        }
        sb.Outdent().NewLine();

        if (FindCancellationMember(type) is { } cancellation)
        {
            // as today's GetCancellationToken override, without needing a factory instance
            sb.NewLine().Append("internal static global::System.Threading.CancellationToken GetNpgsqlCancellation(")
                .Append(declaredType).Append(" args)").Indent().NewLine();
            if (type.IsAnonymous)
            {
                sb.Append("var typed = Cast(args, ").Append(type.ShapeLambda).Append("); // expected shape").NewLine()
                    .Append("return typed.").Append(cancellation.CodeName).Append(";");
            }
            else
            {
                sb.Append("return args.").Append(cancellation.CodeName).Append(";");
            }
            sb.Outdent().NewLine();
        }

        if (FindRowCountMember(type) is { } rowCount)
        {
            // as today's PostProcess override (SetRowCount), without needing a factory instance
            sb.NewLine().Append("internal static void SetNpgsqlRowCount(")
                .Append(declaredType).Append(" args, int rowCount)").Indent().NewLine()
                .Append("args.").Append(rowCount.CodeName).Append(" = rowCount;").Outdent().NewLine();
        }

        static void WriteParameterAdds(CodeWriter sb, in RewrittenStatement statement, bool[] added)
        {
            foreach (var index in statement.Parameters) // $1, $2, ... in order
            {
                sb.Append("cmd.Parameters.Add(arg").Append(index);
                if (added[index]) sb.Append(".Clone()");
                sb.Append(");").NewLine();
                added[index] = true;
            }
        }
    }

    /// <summary>The member that supplies the cancellation token, as today's <c>GetCancellationToken</c> picks it.</summary>
    private static ParamMember? FindCancellationMember(ParamPlan plan)
    {
        foreach (var member in plan.Members)
        {
            if (member.IsMapped && member.IsCancellation) return member;
        }
        return null;
    }

    /// <summary>The <c>[RowCount]</c> member, set after the call as today's <c>PostProcess</c> sets it.</summary>
    private static ParamMember? FindRowCountMember(ParamPlan plan)
    {
        if (plan.IsAnonymous) return null;
        foreach (var member in plan.Members)
        {
            if (member.IsMapped && member.IsRowCount) return member;
        }
        return null;
    }

    /// <summary>
    /// Multi-exec: the whole list as one <c>NpgsqlBatch</c>, each item adding its statements via
    /// the factory's <c>AddNpgsql</c>; today's call follows as the fallback.
    /// </summary>
    private static void WriteNpgsqlMultiArm(CodeWriter sb, OperationFlags flags, in EquatableArray<MethodParam> methodParameters,
        string castType, int factoryIndex, bool hasRowCount)
    {
        bool hasTransaction = HasParam(methodParameters, "transaction");
        sb.Append("if (cnn is ").Append(NpgsqlConnectionType).Append(" npgsql");
        if (hasTransaction) sb.Append(" && transaction is null or ").Append(NpgsqlTransactionType);
        sb.Append(")").Indent().NewLine();

        bool isAsync = flags.HasAny(OperationFlags.Async);
        sb.Append("return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteMulti").Append(isAsync ? "Async" : "")
            .Append("(npgsql, ").Append(hasTransaction ? "transaction" : "null").Append(", ")
            .Append(HasParam(methodParameters, "commandTimeout") ? "commandTimeout" : "null").Append(", (")
            .Append(castType).Append(")param!, CommandFactory").Append(factoryIndex).Append(".AddNpgsql");
        if (isAsync)
        {
            sb.Append(", ").Append(HasParam(methodParameters, "cancellationToken") ? "cancellationToken" : "default");
        }
        if (hasRowCount)
        {
            // as today's batch path: each item gets the rows its own statements affected
            sb.Append(", rowCount: CommandFactory").Append(factoryIndex).Append(".SetNpgsqlRowCount");
        }
        sb.Append(");").Outdent().NewLine();
    }

    private static void WriteNpgsqlArm(CodeWriter sb, InterceptedMethod method, RowPlan? resultPlan, OperationFlags flags,
        ParamPlan parameterType, in EquatableArray<MethodParam> methodParameters, in RowReaderState readers,
        int factoryIndex, AdditionalCommandState? additionalCommandState)
    {
        sb.Append("if (cnn is ").Append(NpgsqlConnectionType).Append(" npgsql");
        bool hasTransaction = HasParam(methodParameters, "transaction");
        if (hasTransaction)
        {
            sb.Append(" && transaction is null or ").Append(NpgsqlTransactionType);
        }
        sb.Append(")").Indent().NewLine();

        bool isQueryList = flags.HasAny(OperationFlags.Query) && !flags.HasAny(OperationFlags.SingleRow);
        bool buffered = flags.HasAny(OperationFlags.Buffered), unbuffered = flags.HasAny(OperationFlags.Unbuffered);
        sb.Append("return ");
        if (isQueryList && !buffered && !unbuffered)
        {
            // "either" (flagged as neither): decided by the caller's buffered argument, as today's Command<T>.Query
            sb.Append("buffered ? ");
            WriteNpgsqlCall(sb, method, resultPlan, flags, parameterType, methodParameters, readers, factoryIndex, additionalCommandState, unbuffered: false);
            sb.Append(" : ");
            WriteNpgsqlCall(sb, method, resultPlan, flags, parameterType, methodParameters, readers, factoryIndex, additionalCommandState, unbuffered: true);
        }
        else
        {
            WriteNpgsqlCall(sb, method, resultPlan, flags, parameterType, methodParameters, readers, factoryIndex, additionalCommandState,
                unbuffered: isQueryList && unbuffered);
        }
        sb.Append(";").Outdent().NewLine();
    }

    /// <summary>The helper call that runs the command, as an expression.</summary>
    private static void WriteNpgsqlCall(CodeWriter sb, InterceptedMethod method, RowPlan? resultPlan, OperationFlags flags,
        ParamPlan parameterType, in EquatableArray<MethodParam> methodParameters, in RowReaderState readers,
        int factoryIndex, AdditionalCommandState? additionalCommandState, bool unbuffered)
    {
        bool isAsync = flags.HasAny(OperationFlags.Async);
        bool wrapEnumerable = !unbuffered && flags.HasAll(OperationFlags.Async | OperationFlags.Query | OperationFlags.Buffered);
        if (wrapEnumerable) sb.Append("global::Dapper.DapperAotExtensions.AsEnumerableAsync(");
        sb.Append("global::Dapper.Aot.Generated.NpgsqlHelpers.");

        if (flags.HasAny(OperationFlags.Query))
        {
            sb.Append("Query").Append((flags & (OperationFlags.SingleRow | OperationFlags.AtLeastOne | OperationFlags.AtMostOne)) switch
            {
                OperationFlags.SingleRow => "FirstOrDefault",
                OperationFlags.SingleRow | OperationFlags.AtLeastOne => "First",
                OperationFlags.SingleRow | OperationFlags.AtMostOne => "SingleOrDefault",
                OperationFlags.SingleRow | OperationFlags.AtLeastOne | OperationFlags.AtMostOne => "Single",
                _ => unbuffered ? "Unbuffered" : "Buffered",
            });
        }
        else
        {
            sb.Append("Execute").Append(flags.HasAny(OperationFlags.Scalar) ? "Scalar" : "");
        }
        sb.Append(isAsync ? "Async" : "");
        if (flags.HasAny(OperationFlags.Scalar) && method.Arity == 1)
        {
            sb.Append("<").Append(resultPlan?.TypeName).Append(">");
        }

        var args = parameterType.IsAnonymous ? "param" : "(" + parameterType.TypeName + ")param!";
        var transaction = HasParam(methodParameters, "transaction") ? "transaction" : "null";
        var timeout = HasParam(methodParameters, "commandTimeout") ? "commandTimeout" : "null";
        if (unbuffered)
        {
            // the helper builds the command on the first MoveNext, as today
            sb.Append("(npgsql, ").Append(transaction).Append(", ").Append(timeout).Append(", ").Append(args)
                .Append(", CommandFactory").Append(factoryIndex).Append(".CreateNpgsql");
        }
        else
        {
            sb.Append("(CommandFactory").Append(factoryIndex).Append(".CreateNpgsql(npgsql, ")
                .Append(transaction).Append(", ").Append(timeout).Append(", ").Append(args).Append(")");
        }

        if (flags.HasAny(OperationFlags.Query))
        {
            sb.Append(", ").AppendReader(resultPlan, readers, flags);
        }
        if (isAsync)
        {
            // as today: an explicit token that can cancel wins, else the args' own token member
            bool explicitToken = HasParam(methodParameters, "cancellationToken");
            sb.Append(", ");
            if (FindCancellationMember(parameterType) is not null)
            {
                if (explicitToken) sb.Append("cancellationToken.CanBeCanceled ? cancellationToken : ");
                sb.Append("CommandFactory").Append(factoryIndex).Append(".GetNpgsqlCancellation(").Append(args).Append(")");
            }
            else
            {
                sb.Append(explicitToken ? "cancellationToken" : "default");
            }
        }
        if (!unbuffered && flags.HasAny(OperationFlags.Query) && !flags.HasAny(OperationFlags.SingleRow) && additionalCommandState is { HasRowCountHint: true })
        {
            if (additionalCommandState.RowCountHintMemberName is null)
            {
                sb.Append(", rowCountHint: ").Append(additionalCommandState.RowCountHint);
            }
            else if (!parameterType.IsAnonymous)
            {
                sb.Append(", rowCountHint: ((").Append(parameterType.TypeName).Append(")param!).").Append(additionalCommandState.RowCountHintMemberName);
            }
        }
        if (FindRowCountMember(parameterType) is not null)
        {
            // as today's PostProcess: after the reader is consumed (or the command run), not on failure
            sb.Append(", rowCount: ");
            if (unbuffered) sb.Append("CommandFactory").Append(factoryIndex).Append(".SetNpgsqlRowCount");
            else sb.Append("rows => CommandFactory").Append(factoryIndex).Append(".SetNpgsqlRowCount(").Append(args).Append(", rows)");
        }
        sb.Append(")");
        if (wrapEnumerable) sb.Append(")");
        if ((flags.HasAny(OperationFlags.Scalar) || (flags.HasAny(OperationFlags.SingleRow) && !flags.HasAny(OperationFlags.AtLeastOne)))
            && method.ReturnValueNeedsNullForgiving)
        {
            sb.Append("!"); // as today's call: Dapper's own NRT oddities
        }
    }
}

/// <summary>
/// A call-site's SQL as Npgsql statements: native <c>$n</c> text, and for each placeholder the
/// index of the bound member that supplies it. Part of the interceptor and factory keys.
/// </summary>
internal sealed class NpgsqlPlan(EquatableArray<RewrittenStatement> statements, bool isMulti = false) : IEquatable<NpgsqlPlan>
{
    public EquatableArray<RewrittenStatement> Statements { get; } = statements;

    /// <summary>Multi-exec: the factory adds each item's statements to one shared batch.</summary>
    public bool IsMulti { get; } = isMulti;

    public bool Equals(NpgsqlPlan? other) => other is not null && IsMulti == other.IsMulti && Statements.Equals(other.Statements);
    public override bool Equals(object? obj) => Equals(obj as NpgsqlPlan);
    public override int GetHashCode() => Statements.GetHashCode();
}
