#nullable enable
#pragma warning disable IDE0078 // unnecessary suppression is necessary
#pragma warning disable CS9270 // SDK-dependent change to interceptors usage
namespace Dapper.AOT // interceptors must be in a known namespace
{
    file static class DapperGeneratedInterceptors
    {
        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/CancellationNonConstantSql.input.cs", 15, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync0(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, KnownParameters
            // takes parameter: <anonymous type: int id, CancellationToken cancellation, string name>
            // parameter map: (deferred)
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, default, commandTimeout.GetValueOrDefault(), CommandFactory0.Instance).ExecuteAsync(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/CancellationNonConstantSql.input.cs", 18, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync1(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, KnownParameters
            // takes parameter: global::Foo.MyArgs
            // parameter map: (deferred)
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, default, commandTimeout.GetValueOrDefault(), CommandFactory1.Instance).ExecuteAsync((global::Foo.MyArgs)param!);

        }

        private class CommonCommandFactory<T> : global::Dapper.CommandFactory<T>
        {
            public override global::System.Data.Common.DbCommand GetCommand(global::System.Data.Common.DbConnection connection, string sql, global::System.Data.CommandType commandType, T args)
            {
                var cmd = base.GetCommand(connection, sql, commandType, args);
                // apply special per-provider command initialization logic for OracleCommand
                if (cmd is global::Oracle.ManagedDataAccess.Client.OracleCommand cmd0)
                {
                    cmd0.BindByName = true;
                    cmd0.InitialLONGFetchSize = -1;

                }
                return cmd;
            }

        }

        private static readonly CommonCommandFactory<object?> DefaultCommandFactory = new();

        private sealed class CommandFactory0 : CommonCommandFactory<object?> // <anonymous type: int id, CancellationToken cancellation, string name>
        {
            internal static readonly CommandFactory0 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellation = default(global::System.Threading.CancellationToken), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                var sql = cmd.CommandText;
                var commandType = cmd.CommandType;
                if (Include(sql, commandType, "id"))
                {
                    p = cmd.CreateParameter();
                    p.ParameterName = "id";
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.Value = AsValue(typed.id);
                    ps.Add(p);

                }

                if (Include(sql, commandType, "name"))
                {
                    p = cmd.CreateParameter();
                    p.ParameterName = "name";
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    ps.Add(p);

                }

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellation = default(global::System.Threading.CancellationToken), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                var sql = cmd.CommandText;
                var commandType = cmd.CommandType;
                if (Include(sql, commandType, "id"))
                {
                    ps["id"].Value = AsValue(typed.id);

                }
                if (Include(sql, commandType, "name"))
                {
                    ps["name"].Value = AsValue(typed.name);

                }

            }
            public override global::System.Threading.CancellationToken GetCancellationToken(object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellation = default(global::System.Threading.CancellationToken), name = default(string)! }); // expected shape
                return typed.cancellation;
            }
            public override bool CanPrepare => true;

        }

        private sealed class CommandFactory1 : CommonCommandFactory<global::Foo.MyArgs>
        {
            internal static readonly CommandFactory1 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.MyArgs args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                var sql = cmd.CommandText;
                var commandType = cmd.CommandType;
                if (Include(sql, commandType, "Id"))
                {
                    p = cmd.CreateParameter();
                    p.ParameterName = "Id";
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.Value = AsValue(args.Id);
                    ps.Add(p);

                }

                if (Include(sql, commandType, "Name"))
                {
                    p = cmd.CreateParameter();
                    p.ParameterName = "Name";
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, args.Name);
                    ps.Add(p);

                }

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.MyArgs args)
            {
                var ps = cmd.Parameters;
                var sql = cmd.CommandText;
                var commandType = cmd.CommandType;
                if (Include(sql, commandType, "Id"))
                {
                    ps["Id"].Value = AsValue(args.Id);

                }
                if (Include(sql, commandType, "Name"))
                {
                    ps["Name"].Value = AsValue(args.Name);

                }

            }
            public override global::System.Threading.CancellationToken GetCancellationToken(global::Foo.MyArgs args)
            {
                return args.Cancellation;
            }
            public override bool CanPrepare => true;

        }


    }
}
namespace System.Runtime.CompilerServices
{
    // this type is needed by the compiler to implement interceptors - it doesn't need to
    // come from the runtime itself, though

    [global::System.Diagnostics.Conditional("DEBUG")] // not needed post-build, so: evaporate
    [global::System.AttributeUsage(global::System.AttributeTargets.Method, AllowMultiple = true)]
    sealed file class InterceptsLocationAttribute : global::System.Attribute
    {
        public InterceptsLocationAttribute(string path, int lineNumber, int columnNumber)
        {
            _ = path;
            _ = lineNumber;
            _ = columnNumber;
        }
    }
}