#nullable enable
#pragma warning disable IDE0078 // unnecessary suppression is necessary
#pragma warning disable CS9270 // SDK-dependent change to interceptors usage
namespace Dapper.AOT // interceptors must be in a known namespace
{
    file static class DapperGeneratedInterceptors
    {
        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/LiteralTokens.input.cs", 10, 23)]
        internal static int QuerySingle0(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, SingleRow, Text, AtLeastOne, AtMostOne, KnownParameters
            // takes parameter: <anonymous type: int Admin, int a>
            // parameter map: a
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory0.Instance).QuerySingle(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/LiteralTokens.input.cs", 17, 23)]
        internal static int Execute1(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: bool flag, Kind kind, int? maybe, int[] ids>
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory1.Instance).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/LiteralTokens.input.cs", 23, 23)]
        internal static int Execute2(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: int id>
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory2.Instance).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/LiteralTokens.input.cs", 27, 23)]
        internal static int Execute3(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::System.Collections.Generic.List<global::LiteralTokens.Row>
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory3.Instance).Execute((global::System.Collections.Generic.List<global::LiteralTokens.Row>)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/LiteralTokens.input.cs", 31, 23)]
        internal static int Execute4(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, KnownParameters
            // takes parameter: <anonymous type: int id, string name>
            // parameter map: (deferred)
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, default, commandTimeout.GetValueOrDefault(), CommandFactory4.Instance).Execute(param);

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

        private sealed class CommandFactory0 : CommonCommandFactory<object?> // <anonymous type: int Admin, int a>
        {
            internal static readonly CommandFactory0 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { Admin = default(int), a = default(int) }); // expected shape
                cmd.CommandText = string.Concat("select Id from Users where UserTypeId = ", typed.Admin.ToString(global::System.Globalization.CultureInfo.InvariantCulture), " and A = @a");
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "a";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.a);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { Admin = default(int), a = default(int) }); // expected shape
                cmd.CommandText = string.Concat("select Id from Users where UserTypeId = ", typed.Admin.ToString(global::System.Globalization.CultureInfo.InvariantCulture), " and A = @a");
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.a);

            }

        }

        private sealed class CommandFactory1 : CommonCommandFactory<object?> // <anonymous type: bool flag, Kind kind, int? maybe, int[] ids>
        {
            internal static readonly CommandFactory1 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { flag = default(bool), kind = default(global::LiteralTokens.Kind), maybe = default(int?), ids = default(int[])! }); // expected shape
                #pragma warning disable CS0618 // literal injection: this *is* the library usage
                cmd.CommandText = string.Concat("update t set x = ", (typed.flag ? "1" : "0"), ", note = '{=flag}' where kind = ", global::Dapper.SqlMapper.Format(typed.kind), " and (y = ", global::Dapper.SqlMapper.Format(typed.maybe), " or id in ", global::Dapper.SqlMapper.Format(typed.ids), ") -- {=kind}");
                #pragma warning restore CS0618

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { flag = default(bool), kind = default(global::LiteralTokens.Kind), maybe = default(int?), ids = default(int[])! }); // expected shape
                #pragma warning disable CS0618 // literal injection: this *is* the library usage
                cmd.CommandText = string.Concat("update t set x = ", (typed.flag ? "1" : "0"), ", note = '{=flag}' where kind = ", global::Dapper.SqlMapper.Format(typed.kind), " and (y = ", global::Dapper.SqlMapper.Format(typed.maybe), " or id in ", global::Dapper.SqlMapper.Format(typed.ids), ") -- {=kind}");
                #pragma warning restore CS0618

            }

        }

        private sealed class CommandFactory2 : CommonCommandFactory<object?> // <anonymous type: int id>
        {
            internal static readonly CommandFactory2 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                cmd.CommandText = string.Concat("delete from t where id = ", typed.id.ToString(global::System.Globalization.CultureInfo.InvariantCulture), " and z = {=nope}");

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                cmd.CommandText = string.Concat("delete from t where id = ", typed.id.ToString(global::System.Globalization.CultureInfo.InvariantCulture), " and z = {=nope}");

            }

        }

        private sealed class CommandFactory3 : CommonCommandFactory<global::LiteralTokens.Row>
        {
            internal static readonly CommandFactory3 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::LiteralTokens.Row args)
            {
                cmd.CommandText = string.Concat("insert into t (id) values (", args.Id.ToString(global::System.Globalization.CultureInfo.InvariantCulture), ")");

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::LiteralTokens.Row args)
            {
                cmd.CommandText = string.Concat("insert into t (id) values (", args.Id.ToString(global::System.Globalization.CultureInfo.InvariantCulture), ")");

            }

        }

        private sealed class CommandFactory4 : CommonCommandFactory<object?> // <anonymous type: int id, string name>
        {
            internal static readonly CommandFactory4 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                cmd.CommandText = InjectLiterals(cmd.CommandText, cmd.CommandType, global::Dapper.SqlSyntax.General, typed, (__name, __args) =>
                {
                    if (string.Equals(__name, "id", global::System.StringComparison.OrdinalIgnoreCase)) return __args.id.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                    return null;
                });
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
                PassByPosition(in cmd, global::Dapper.SqlSyntax.General, global::Dapper.SqlMapper.Settings.UseIncrementalPseudoPositionalParameterNames);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                cmd.CommandText = InjectLiterals(cmd.CommandText, cmd.CommandType, global::Dapper.SqlSyntax.General, typed, (__name, __args) =>
                {
                    if (string.Equals(__name, "id", global::System.StringComparison.OrdinalIgnoreCase)) return __args.id.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                    return null;
                });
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