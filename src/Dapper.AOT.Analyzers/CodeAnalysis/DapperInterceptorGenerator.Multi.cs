using Dapper.CodeAnalysis.Model;
using Dapper.Internal;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace Dapper.CodeAnalysis;

public sealed partial class DapperInterceptorGenerator
{
    private static bool TryWriteMultiExecImplementation(
        CodeWriter sb,
        OperationFlags flags,
        OperationFlags commandTypeMode,
        ParamPlan? parameterType,
        string map, bool cache,
        EquatableArray<MethodParam> methodParameters,
        CommandFactoryState factories,
        string? fixedSql,
        AdditionalCommandState? additionalCommandState,
        NpgsqlPlan? npgsql = null,
        LiteralPlan? literals = null)
    {
        if (!flags.HasAny(OperationFlags.Execute))
        {
            // only EXECUTE is supported for collections
            return false;
        }

        if (parameterType is { IsCollection: true, Element: { } elementPlan, CastType: { } castType })
        {
            WriteMultiExecExpression(elementPlan, castType);
            return true;
        }

        // no multi type found to cast to, so not using multiexec
        return false;

        void WriteMultiExecExpression(ParamPlan elementType, string castType)
        {
            // once: GetIndex counts cached instances
            int factoryIndex = -1;
            int? factorySubIndex = null;
            if (flags.HasAny(OperationFlags.HasParameters))
            {
                factoryIndex = factories.GetIndex(elementType, map, cache, additionalCommandState, out factorySubIndex, npgsql, literals);
            }
            if (npgsql is { IsMulti: true } && factoryIndex >= 0)
            {
                WriteNpgsqlMultiArm(sb, flags, methodParameters, castType, factoryIndex, FindRowCountMember(elementType) is not null);
            }

            // return Command<type>
            sb.Append("return global::Dapper.DapperAotExtensions.Command");

            // return Command<type>(...).
            WriteBatchCommandArguments(elementType, factoryIndex, factorySubIndex);

            // return Command<type>(...).ExecuteAsync((cast)param, ...);
            bool isAsync = flags.HasAny(OperationFlags.Async);
            sb.Append("Execute").Append(isAsync ? "Async" : "").Append("(");
            sb.Append("(").Append(castType).Append(")param!");
            if (additionalCommandState?.BatchSize is { } batchSize)
            {
                sb.Append(", batchSize: ").Append(batchSize);
            }
            if (isAsync && HasParam(methodParameters, "cancellationToken"))
            {
                sb.Append(", cancellationToken: ").Append(Forward(methodParameters, "cancellationToken"));
            }
            sb.Append(");").NewLine();
        }

        void WriteBatchCommandArguments(ParamPlan elementType, int factoryIndex, int? factorySubIndex)
        {
            // cnn, transaction, sql
            sb.Append("(cnn, ").Append(Forward(methodParameters, "transaction")).Append(", ");
            if (fixedSql is not null)
            {
                sb.AppendVerbatimLiteral(fixedSql).Append(", ");
            }
            else
            {
                sb.Append("sql, ");
            }

            // commandType
            if (commandTypeMode == 0)
            {   // not hard-coded
                if (HasParam(methodParameters, "command"))
                {
                    sb.Append("command.GetValueOrDefault()");
                }
                else
                {
                    sb.Append("default");
                }
            }
            else
            {
                sb.Append("global::System.Data.CommandType.").Append(commandTypeMode.ToString());
            }

            // timeout
            sb.Append(", ")
              .Append(Forward(methodParameters, "commandTimeout"))
              .Append(HasParam(methodParameters, "commandTimeout") ? ".GetValueOrDefault()" : "")
              .Append(", ");

            // commandFactory
            if (flags.HasAny(OperationFlags.HasParameters))
            {
                sb.Append("CommandFactory").Append(factoryIndex).Append(".Instance").Append(factorySubIndex);
            }
            else
            {
                sb.Append("DefaultCommandFactory");
            }
            sb.Append(").");
        }
    }
}