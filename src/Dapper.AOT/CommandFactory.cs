using Dapper.Internal;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Dapper;

/// <summary>
/// Allows an implementation to control how an ADO.NET command is constructed
/// </summary>
public abstract class CommandFactory
{

    /// <summary>
    /// Provides a basic determination of whether a parameter is used in a query and should be included
    /// </summary>
    protected static bool Include(string sql, CommandType commandType, string name)
    {
        Debug.Assert(sql is not null);
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }
        if (commandType == CommandType.Text)
        {
            int startIndex = 0;
            while (true)
            {
                var found = sql!.IndexOf(name, startIndex, StringComparison.OrdinalIgnoreCase);
                if (found < 0) return false; // not found

                if (found != 0 && sql[found - 1] is '@' or '$' or ':' or '?')
                {
                    // so definitely have @foo (or similar) - exclude over-hits
                    if (sql.Length == found + name.Length)
                    {
                        return true;
                    }
                    // test the *next* char to see if OK
                    char c = sql[found + name.Length];
                    if (char.IsLetterOrDigit(c) || c == '_')
                    {
                        // part of another variable; keep looking
                    }
                    else
                    {
                        return true;
                    }
                }
                startIndex = found + 1;
            }
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// Dapper's literal injection for SQL known only at run time: each <c>{=name}</c> outside
    /// strings and comments is replaced by <paramref name="format"/>'s text for <c>name</c>; a
    /// token for which it returns <see langword="null"/> is left as written.
    /// </summary>
    /// <remarks>This runs on every call, so the common case (no <c>{=</c> at all) is a single inlined scan.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static string InjectLiterals<TArgs>(string sql, CommandType commandType, SqlSyntax syntax, TArgs args, Func<string, TArgs, string?> format)
        => commandType == CommandType.Text && SqlAnalysis.Lexing.SqlLiteralTokens.MayContain(sql)
            ? InjectLiteralsSlow(sql, syntax, args, format) : sql;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string InjectLiteralsSlow<TArgs>(string sql, SqlSyntax syntax, TArgs args, Func<string, TArgs, string?> format)
    {
        var tokens = SqlAnalysis.Lexing.SqlLiteralTokens.Find(sql, SqlAnalysis.Lexing.SqlDialect.FromSqlSyntax((int)syntax));
        if (tokens is null) return sql;
        var values = new string?[tokens.Count];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = format(tokens[i].GetParameterName(sql), args);
        }
        return SqlAnalysis.Lexing.SqlLiteralTokens.Replace(sql, tokens, values);
    }

    /// <summary>
    /// Dapper's pseudo-positional parameters for SQL known only at run time, as vanilla's
    /// <c>PassByPosition</c>: each <c>?name?</c> outside strings and comments that names a
    /// parameter becomes <c>?</c>, and the parameters are those, in that order (others are
    /// dropped); a <c>?name?</c> naming no parameter is left as written. Each name may be used
    /// once. With <paramref name="incrementalNames"/>, the parameters are renamed 1, 2, 3...
    /// </summary>
    /// <remarks>This runs on every call, so the common case (no <c>?</c> at all) is a single inlined scan.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void PassByPosition(in UnifiedCommand command, SqlSyntax syntax, bool incrementalNames)
    {
        if (command.CommandType == CommandType.Text && SqlAnalysis.Lexing.SqlPseudoPositionalTokens.MayContain(command.CommandText))
        {
            PassByPositionSlow(in command, syntax, incrementalNames);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void PassByPositionSlow(in UnifiedCommand command, SqlSyntax syntax, bool incrementalNames)
    {
        var ps = command.Parameters;
        if (ps.Count == 0) return;
        var sql = command.CommandText;
        var tokens = SqlAnalysis.Lexing.SqlPseudoPositionalTokens.Find(sql, SqlAnalysis.Lexing.SqlDialect.FromSqlSyntax((int)syntax));
        if (tokens is null) return;

        var byName = new Dictionary<string, DbParameter>(ps.Count, StringComparer.Ordinal);
        foreach (DbParameter p in ps)
        {
            if (!string.IsNullOrEmpty(p.ParameterName)) byName[p.ParameterName] = p;
        }
        var consumed = new HashSet<string>(StringComparer.Ordinal);
        var values = new string?[tokens.Count];
        bool first = true;
        int index = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            var key = tokens[i].GetParameterName(sql);
            if (!consumed.Add(key))
            {
                throw new InvalidOperationException("When passing parameters by position, each parameter can only be referenced once");
            }
            if (byName.TryGetValue(key, out var p))
            {
                if (first)
                {
                    first = false;
                    ps.Clear(); // only once we are sure the pattern is in use
                }
                if (incrementalNames) p.ParameterName = (++index).ToString(CultureInfo.InvariantCulture);
                ps.Add(p);
                byName.Remove(key);
                values[i] = "?";
            }
            // otherwise left as written, for simple debugging
        }
        if (!first) command.CommandText = SqlAnalysis.Lexing.SqlLiteralTokens.Replace(sql, tokens, values);
    }

    private static readonly object[] s_BoxedInt32 = [-1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
    private static readonly object s_BoxedTrue = true, s_BoxedFalse = false;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue(int value)
        => value >= -1 && value <= 10 ? s_BoxedInt32[value + 1] : value;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue(int? value)
        => value.HasValue ? AsValue(value.GetValueOrDefault()) : DBNull.Value;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue(bool value)
        => value ? s_BoxedTrue : s_BoxedFalse;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue(bool? value)
        => value.HasValue ? (value.GetValueOrDefault() ? s_BoxedTrue : s_BoxedFalse) : DBNull.Value;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue<T>(T? value) where T : struct
        => value.HasValue ? AsValue(value.GetValueOrDefault()) : DBNull.Value;

    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static object AsValue(object? value)
        => value ?? DBNull.Value;


    /// <summary>
    /// Wrap a value for use in an ADO.NET parameter
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object AsGenericValue<T>(T value)
    {
        // note JIT elide here
        if (typeof(T) == typeof(bool)) return AsValue(Unsafe.As<T, bool>(ref value));
        if (typeof(T) == typeof(bool?)) return AsValue(Unsafe.As<T, bool?>(ref value));
        if (typeof(T) == typeof(int)) return AsValue(Unsafe.As<T, int>(ref value));
        if (typeof(T) == typeof(int?)) return AsValue(Unsafe.As<T, int?>(ref value));
        return AsValue((object?)value);
    }

    /// <summary>
    /// Gets the default size to use for parameters; to override, see <see cref="DbValueAttribute.Size"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void SetValueWithDefaultSize(DbParameter parameter, string? value)
    {
        // fixing the defined length avoids query plan mismatch due to constantly different
        // parameters; mirror Dapper vanilla size behaviour; see
        // https://github.com/DapperLib/DapperAOT/issues/95 for more context
        const int DefaultLength = 4000, Max = -1; // see DbString.DefaultLength in Dapper
        if (value is null)
        {
            parameter.Value = DBNull.Value;
            parameter.Size = DefaultLength;
        }
        else
        {
            parameter.Value = value;
            var len = value.Length;
            parameter.Size = len <= DefaultLength ? DefaultLength : Max;
        }
    }

    /// <summary>
    /// Flexibly parse an <see cref="object"/> as a value of type <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Parse<T>(object? value) => CommandUtils.As<T>(value);

    /// <summary>
    /// Allows the caller to cast values by providing a template shape - in particular this allows anonymous types to be accessed in type-safe code
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Used for type inference")]
    protected static T Cast<T>(object? value, Func<T> shape) => (T)value!;

    internal abstract void PostProcessObject(in UnifiedCommand command, object? args, int rowCount);

    /// <summary>
    /// Gets a shared command-factory with minimal command processing
    /// </summary>
    public static CommandFactory<object?> Simple => CommandFactory<object?>.Default;

    /// <summary>
    /// Indicates whether this command is suitable for <see cref="DbCommand.Prepare"/> usage
    /// </summary>
    public virtual bool CanPrepare => false;

    /// <summary>
    /// Provides an opportunity to recycle and reuse command instances
    /// </summary>
    public virtual bool TryRecycle(DbCommand command) => false;

    /// <summary>
    /// Provides an opportunity to recycle and reuse command instances
    /// </summary>
    protected static bool TryRecycleInterlocked(ref DbCommand? storage, DbCommand command, DbCommandCache? cache = null)
    {
        // detach and recycle
        command.Connection = null;
        command.Transaction = null;
        if (Interlocked.CompareExchange(ref storage, command, null) is null)
        {
            return true;
        }
        return cache is not null && cache.TryPut(command);
    }

    /// <summary>
    /// Provides an opportunity to recycle and reuse command instances
    /// </summary>
    protected static bool TryRecycleThreadStatic(ref DbCommand? storage, DbCommand command, DbCommandCache? cache = null)
    {
        // detach and recycle
        command.Connection = null;
        command.Transaction = null;
        if (storage is null)
        {
            storage = command;
            return true;
        }
        return cache is not null && cache.TryPut(command);
    }


    /// <summary>
    /// A simple store for command re-use.
    /// </summary>
    protected sealed class DbCommandCache(int capacity = 16)
    {
        private readonly ConcurrentQueue<DbCommand> store = [];
        internal bool TryPut(DbCommand command)
        {
            if (store.Count < capacity) // not exact - inherent race condition
            {
                store.Enqueue(command);
                return true;
            }
            return false;
        }

        internal DbCommand? TryTake()
            => store.TryDequeue(out var cmd) ? cmd : null;
    }
}

/// <summary>
/// Allows an implementation to control how an ADO.NET command is constructed
/// </summary>
public class CommandFactory<T> : CommandFactory
{
    internal static readonly CommandFactory<T> Default = new();

    /// <summary>
    /// Create a new instance
    /// </summary>
    protected CommandFactory() { }

    /// <summary>
    /// Provide and configure an ADO.NET command that can perform the requested operation
    /// </summary>
#pragma warning disable IDE0079 // unnecessary suppression; it is necessary on some TFMs
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2249:Consider using 'string.Contains' instead of 'string.IndexOf'", Justification = "Not available in all target frameworks; readability is fine")]
#pragma warning restore IDE0079
    public virtual DbCommand GetCommand(DbConnection connection, string sql, CommandType commandType, T args)
    {
        // default behavior assumes no args, no special logic
        var cmd = connection.CreateCommand();
        Initialize(new(cmd), sql, commandType, args);
        return cmd;
    }

    internal void Initialize(in UnifiedCommand cmd,
        string sql, CommandType commandType, T args)
    {
        cmd.CommandText = sql;
        cmd.CommandType = commandType != 0 ? commandType : DapperAotExtensions.GetCommandType(sql);
        AddParameters(in cmd, args);
    }

    /// <summary>
    /// Gets the cancellation-token associated with a command
    /// </summary>
    public virtual CancellationToken GetCancellationToken(T args) => default;

    internal override sealed void PostProcessObject(in UnifiedCommand command, object? args, int rowCount) => PostProcess(in command, (T)args!, rowCount);

    /// <summary>
    /// Allows an implementation to process output parameters etc after an operation has completed
    /// </summary>
    public virtual void PostProcess(in UnifiedCommand command, T args, int rowCount) { }

    /// <summary>
    /// Add parameters with values
    /// </summary>
    public virtual void AddParameters(in UnifiedCommand command, T args)
    {
    }

    /// <summary>
    /// Update parameter values
    /// </summary>
    public virtual void UpdateParameters(in UnifiedCommand command, T args)
    {
        if (command.Parameters.Count != 0) // try to avoid rogue "dirty" checks
        {
            command.Parameters.Clear();
        }
        AddParameters(in command, args);
    }

    /// <summary>
    /// Provides an opportunity to recycle and reuse command instances
    /// </summary>
    protected DbCommand? TryReuseThreadStatic(ref DbCommand? storage, string sql, CommandType commandType, T args, DbCommandCache? cache = null)
    {
        var cmd = storage ?? cache?.TryTake();
        storage = null;
        if (cmd is not null)
        {
            // try to avoid any dirty detection in the setters
            if (cmd.CommandText != sql) cmd.CommandText = sql;
            if (cmd.CommandType != commandType) cmd.CommandType = commandType;
            UpdateParameters(new(cmd), args);
        }
        return cmd;
    }

    /// <summary>
    /// Provides an opportunity to recycle and reuse command instances
    /// </summary>
    protected DbCommand? TryReuseInterlocked(ref DbCommand? storage, string sql, CommandType commandType, T args, DbCommandCache? cache = null)
    {
        var cmd = Interlocked.Exchange(ref storage, null) ?? cache?.TryTake();
        if (cmd is not null)
        {
            // try to avoid any dirty detection in the setters
            if (cmd.CommandText != sql) cmd.CommandText = sql;
            if (cmd.CommandType != commandType) cmd.CommandType = commandType;
            UpdateParameters(new(cmd), args);
        }
        return cmd;
    }

    /// <summary>
    /// Indicates where it is <em>required</em> to invoke post-operation logic to update parameter values.
    /// </summary>
    public virtual bool RequirePostProcess => false;

}