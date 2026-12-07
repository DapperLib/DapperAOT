#nullable enable
#pragma warning disable IDE0078 // unnecessary suppression is necessary
#pragma warning disable CS9270 // SDK-dependent change to interceptors usage
namespace Dapper.AOT // interceptors must be in a known namespace
{
    file static class DapperGeneratedInterceptors
    {
        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 15, 24)]
        internal static global::System.Collections.Generic.IEnumerable<global::Foo.Customer> Query0(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, BindResultsByName, KnownParameters
            // takes parameter: <anonymous type: int id, string name>
            // parameter map: id name
            // returns data: global::Foo.Customer
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBuffered(CommandFactory0.CreateNpgsql(npgsql, transaction, commandTimeout, param), RowFactory0.Instance);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory0.Instance).QueryBuffered(param, RowFactory0.Instance);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 16, 30)]
        internal static global::System.Threading.Tasks.Task<global::System.Collections.Generic.IEnumerable<global::Foo.Customer>> QueryAsync1(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, Async, TypedResult, HasParameters, Buffered, Text, BindResultsByName, KnownParameters
            // takes parameter: <anonymous type: int id, string name>
            // parameter map: id name
            // returns data: global::Foo.Customer
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.DapperAotExtensions.AsEnumerableAsync(global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBufferedAsync(CommandFactory0.CreateNpgsql(npgsql, transaction, commandTimeout, param), RowFactory0.Instance, default));
            }
            return global::Dapper.DapperAotExtensions.AsEnumerableAsync(
                global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory0.Instance).QueryBufferedAsync(param, RowFactory0.Instance));

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 20, 24)]
        internal static int Execute2(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: int id, string name>
            // parameter map: id name
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory1.CreateNpgsql(npgsql, transaction, commandTimeout, param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory1.Instance).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 24, 24)]
        internal static global::Foo.Customer QueryFirst3(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, SingleRow, Text, AtLeastOne, BindResultsByName, KnownParameters
            // takes parameter: <anonymous type: int id>
            // parameter map: id
            // returns data: global::Foo.Customer
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryFirst(CommandFactory2.CreateNpgsql(npgsql, transaction, commandTimeout, param), RowFactory0.Instance);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory2.Instance).QueryFirst(param, RowFactory0.Instance);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 25, 30)]
        internal static global::System.Threading.Tasks.Task<global::Foo.Customer?> QuerySingleOrDefaultAsync4(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, Async, TypedResult, HasParameters, SingleRow, Text, AtMostOne, BindResultsByName, KnownParameters
            // takes parameter: <anonymous type: int id>
            // parameter map: id
            // returns data: global::Foo.Customer
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QuerySingleOrDefaultAsync(CommandFactory2.CreateNpgsql(npgsql, transaction, commandTimeout, param), RowFactory0.Instance, default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory2.Instance).QuerySingleOrDefaultAsync(param, RowFactory0.Instance);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 26, 24)]
        internal static int ExecuteScalar5(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, TypedResult, HasParameters, Text, Scalar, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteScalar<int>(CommandFactory3.CreateNpgsql(npgsql, transaction, commandTimeout, param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory3.Instance).ExecuteScalar<int>(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 27, 30)]
        internal static global::System.Threading.Tasks.Task<object?> ExecuteScalarAsync6(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, Text, Scalar, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteScalarAsync(CommandFactory4.CreateNpgsql(npgsql, transaction, commandTimeout, param), default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory4.Instance).ExecuteScalarAsync(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 28, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync7(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: int id>
            // parameter map: id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteAsync(CommandFactory5.CreateNpgsql(npgsql, transaction, commandTimeout, param), default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory5.Instance).ExecuteAsync(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 31, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync8(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: int id, CancellationToken cancellationToken>
            // parameter map: id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteAsync(CommandFactory6.CreateNpgsql(npgsql, transaction, commandTimeout, param), CommandFactory6.GetNpgsqlCancellation(param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory6.Instance).ExecuteAsync(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 32, 24)]
        internal static int Execute9(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: string name, CancellationToken cancellationToken>
            // parameter map: name
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory7.CreateNpgsql(npgsql, transaction, commandTimeout, param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory7.Instance).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 39, 24)]
        internal static int Execute10(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: int id, string name>
            // parameter map: id name
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory8.CreateNpgsql(npgsql, transaction, commandTimeout, param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory8.Instance).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 40, 30)]
        internal static global::System.Threading.Tasks.Task<int> QueryFirstOrDefaultAsync11(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, Async, TypedResult, HasParameters, SingleRow, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryFirstOrDefaultAsync(CommandFactory9.CreateNpgsql(npgsql, transaction, commandTimeout, param), global::Dapper.RowFactory.Inbuilt.Value<int>(), default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory9.Instance).QueryFirstOrDefaultAsync(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 47, 24)]
        internal static int Execute12(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, CacheCommand, KnownParameters
            // takes parameter: <anonymous type: int id>
            // parameter map: id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory10.CreateNpgsql(npgsql, transaction, commandTimeout, param));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory10.Instance0).Execute(param);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 53, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query13(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Unbuffered, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is false);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryUnbuffered(npgsql, transaction, commandTimeout, param, CommandFactory11.CreateNpgsql, global::Dapper.RowFactory.Inbuilt.Value<int>());
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory11.Instance).QueryUnbuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 54, 45)]
        internal static global::System.Collections.Generic.IAsyncEnumerable<int> QueryUnbufferedAsync14(this global::System.Data.Common.DbConnection cnn, string sql, object? param, global::System.Data.Common.DbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, Async, TypedResult, HasParameters, Unbuffered, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryUnbufferedAsync(npgsql, transaction, commandTimeout, param, CommandFactory11.CreateNpgsql, global::Dapper.RowFactory.Inbuilt.Value<int>(), default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory11.Instance).QueryUnbufferedAsync(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 55, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query15(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Unbuffered, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is false);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryUnbuffered(npgsql, transaction, commandTimeout, param, CommandFactory12.CreateNpgsql, global::Dapper.RowFactory.Inbuilt.Value<int>());
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory12.Instance).QueryUnbuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 58, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query16(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return buffered ? global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBuffered(CommandFactory11.CreateNpgsql(npgsql, transaction, commandTimeout, param), global::Dapper.RowFactory.Inbuilt.Value<int>()) : global::Dapper.Aot.Generated.NpgsqlHelpers.QueryUnbuffered(npgsql, transaction, commandTimeout, param, CommandFactory11.CreateNpgsql, global::Dapper.RowFactory.Inbuilt.Value<int>());
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory11.Instance).Query(param, buffered, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 65, 24)]
        internal static int Execute17(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::System.Collections.Generic.List<global::Foo.Row>
            // parameter map: Big Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteMulti(npgsql, transaction, commandTimeout, (global::System.Collections.Generic.List<global::Foo.Row>)param!, CommandFactory13.AddNpgsql);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory13.Instance).Execute((global::System.Collections.Generic.List<global::Foo.Row>)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 66, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync18(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, Text, KnownParameters
            // takes parameter: global::Foo.Row[]
            // parameter map: Big Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteMultiAsync(npgsql, transaction, commandTimeout, (global::Foo.Row[])param!, CommandFactory13.AddNpgsql, default);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory13.Instance).ExecuteAsync((global::Foo.Row[])param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 67, 24)]
        internal static int Execute19(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::<anonymous type: int a, long b>[]
            // parameter map: a b
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteMulti(npgsql, transaction, commandTimeout, (object?[])param!, CommandFactory14.AddNpgsql);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory14.Instance).Execute((object?[])param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 70, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteAsync20(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, HasParameters, Text, KnownParameters
            // takes parameter: global::System.Collections.Generic.List<global::Foo.Row>
            // parameter map: Big Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory15.Instance).ExecuteAsync((global::System.Collections.Generic.List<global::Foo.Row>)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 77, 24)]
        internal static int Execute21(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::System.Collections.Generic.List<global::Foo.Row>
            // parameter map: Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory16.Instance).Execute((global::System.Collections.Generic.List<global::Foo.Row>)param!, batchSize: 10);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 84, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query22(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: <anonymous type: int[] ids, List<string> names>
            // parameter map: ids names
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBuffered(CommandFactory17.CreateNpgsql(npgsql, transaction, commandTimeout, param), global::Dapper.RowFactory.Inbuilt.Value<int>());
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory17.Instance).QueryBuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 85, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query23(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: <anonymous type: int[] ids>
            // parameter map: ids
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBuffered(CommandFactory18.CreateNpgsql(npgsql, transaction, commandTimeout, param), global::Dapper.RowFactory.Inbuilt.Value<int>());
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory18.Instance).QueryBuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 92, 24)]
        internal static int Execute24(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::Foo.Row
            // parameter map: Amount At Big Flag Id Key Kind Maybe Name Ratio Span When
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory19.CreateNpgsql(npgsql, transaction, commandTimeout, (global::Foo.Row)param!));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory19.Instance).Execute((global::Foo.Row)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 117, 24)]
        internal static int Execute25(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::Foo.Counted
            // parameter map: Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.Execute(CommandFactory20.CreateNpgsql(npgsql, transaction, commandTimeout, (global::Foo.Counted)param!), rowCount: rows => CommandFactory20.SetNpgsqlRowCount((global::Foo.Counted)param!, rows));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory20.Instance).Execute((global::Foo.Counted)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 118, 30)]
        internal static global::System.Threading.Tasks.Task<int> ExecuteScalarAsync26(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, Async, TypedResult, HasParameters, Text, Scalar, KnownParameters
            // takes parameter: global::Foo.Counted
            // parameter map: Id
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteScalarAsync<int>(CommandFactory21.CreateNpgsql(npgsql, transaction, commandTimeout, (global::Foo.Counted)param!), default, rowCount: rows => CommandFactory21.SetNpgsqlRowCount((global::Foo.Counted)param!, rows));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory21.Instance).ExecuteScalarAsync<int>((global::Foo.Counted)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 119, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query27(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: global::Foo.Counted
            // parameter map: Id
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryBuffered(CommandFactory22.CreateNpgsql(npgsql, transaction, commandTimeout, (global::Foo.Counted)param!), global::Dapper.RowFactory.Inbuilt.Value<int>(), rowCount: rows => CommandFactory22.SetNpgsqlRowCount((global::Foo.Counted)param!, rows));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory22.Instance).QueryBuffered((global::Foo.Counted)param!, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 120, 30)]
        internal static global::System.Threading.Tasks.Task<int> QueryFirstAsync28(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, Async, TypedResult, HasParameters, SingleRow, Text, AtLeastOne, KnownParameters
            // takes parameter: global::Foo.Counted
            // parameter map: Id
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryFirstAsync(CommandFactory23.CreateNpgsql(npgsql, transaction, commandTimeout, (global::Foo.Counted)param!), global::Dapper.RowFactory.Inbuilt.Value<int>(), default, rowCount: rows => CommandFactory23.SetNpgsqlRowCount((global::Foo.Counted)param!, rows));
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory23.Instance).QueryFirstAsync((global::Foo.Counted)param!, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 121, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query29(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Unbuffered, Text, KnownParameters
            // takes parameter: global::Foo.Counted
            // parameter map: Id
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is false);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.QueryUnbuffered(npgsql, transaction, commandTimeout, (global::Foo.Counted)param!, CommandFactory24.CreateNpgsql, global::Dapper.RowFactory.Inbuilt.Value<int>(), rowCount: CommandFactory24.SetNpgsqlRowCount);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory24.Instance).QueryUnbuffered((global::Foo.Counted)param!, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 122, 24)]
        internal static int Execute30(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, Text, KnownParameters
            // takes parameter: global::System.Collections.Generic.List<global::Foo.Counted>
            // parameter map: Id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(param is not null);

            if (cnn is global::Npgsql.NpgsqlConnection npgsql && transaction is null or global::Npgsql.NpgsqlTransaction)
            {
                return global::Dapper.Aot.Generated.NpgsqlHelpers.ExecuteMulti(npgsql, transaction, commandTimeout, (global::System.Collections.Generic.List<global::Foo.Counted>)param!, CommandFactory25.AddNpgsql, rowCount: CommandFactory25.SetNpgsqlRowCount);
            }
            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory25.Instance).Execute((global::System.Collections.Generic.List<global::Foo.Counted>)param!);

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 134, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query31(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: <anonymous type: int[] ids>
            // parameter map: ids
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory26.Instance).QueryBuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 137, 24)]
        internal static global::System.Collections.Generic.IEnumerable<int> Query32(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: <anonymous type: int id>
            // returns data: int
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory27.Instance).QueryBuffered(param, global::Dapper.RowFactory.Inbuilt.Value<int>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 140, 24)]
        internal static global::System.Collections.Generic.IEnumerable<string> Query33(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, bool buffered, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Query, TypedResult, HasParameters, Buffered, Text, KnownParameters
            // takes parameter: <anonymous type: string name>
            // parameter map: name
            // returns data: string
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.Text);
            global::System.Diagnostics.Debug.Assert(buffered is true);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.Text, commandTimeout.GetValueOrDefault(), CommandFactory28.Instance).QueryBuffered(param, global::Dapper.RowFactory.Inbuilt.Value<string>());

        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute("Interceptors/NpgsqlRewrite.input.cs", 143, 24)]
        internal static int Execute34(this global::System.Data.IDbConnection cnn, string sql, object? param, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::System.Data.CommandType? commandType)
        {
            // Execute, HasParameters, StoredProcedure, KnownParameters
            // takes parameter: <anonymous type: int id>
            // parameter map: id
            global::System.Diagnostics.Debug.Assert(!string.IsNullOrWhiteSpace(sql));
            global::System.Diagnostics.Debug.Assert((commandType ?? global::Dapper.DapperAotExtensions.GetCommandType(sql)) == global::System.Data.CommandType.StoredProcedure);
            global::System.Diagnostics.Debug.Assert(param is not null);

            return global::Dapper.DapperAotExtensions.Command(cnn, transaction, sql, global::System.Data.CommandType.StoredProcedure, commandTimeout.GetValueOrDefault(), CommandFactory29.Instance).Execute(param);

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

        private sealed class RowFactory0 : global::Dapper.RowFactory<global::Foo.Customer>
        {
            internal static readonly RowFactory0 Instance = new();
            private RowFactory0() {}
            public override object? Tokenize(global::System.Data.Common.DbDataReader reader, global::System.Span<int> tokens, int columnOffset)
            {
                for (int i = 0; i < tokens.Length; i++)
                {
                    int token = -1;
                    var name = reader.GetName(columnOffset);
                    var type = reader.GetFieldType(columnOffset);
                    switch (NormalizedHash(name))
                    {
                        case 926444256U when NormalizedEquals(name, "id"):
                            token = type == typeof(int) ? 0 : 2; // two tokens for right-typed and type-flexible
                            break;
                        case 2369371622U when NormalizedEquals(name, "name"):
                            token = type == typeof(string) ? 1 : 3;
                            break;

                    }
                    tokens[i] = token;
                    columnOffset++;

                }
                return null;
            }
            public override global::Foo.Customer Read(global::System.Data.Common.DbDataReader reader, global::System.ReadOnlySpan<int> tokens, int columnOffset, object? state)
            {
                global::Foo.Customer result = new();
                foreach (var token in tokens)
                {
                    switch (token)
                    {
                        case 0:
                            result.Id = reader.GetInt32(columnOffset);
                            break;
                        case 2:
                            result.Id = GetValue<int>(reader, columnOffset);
                            break;
                        case 1:
                            result.Name = reader.IsDBNull(columnOffset) ? (string?)null : reader.GetString(columnOffset);
                            break;
                        case 3:
                            result.Name = reader.IsDBNull(columnOffset) ? (string?)null : GetValue<string>(reader, columnOffset);
                            break;

                    }
                    columnOffset++;

                }
                return result;

            }

        }

        private sealed class CommandFactory0 : CommonCommandFactory<object?> // <anonymous type: int id, string name>
        {
            internal static readonly CommandFactory0 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);
                ps[1].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select * from customers where name = $1 and id = $2";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg1 = p;
                }
                cmd.Parameters.Add(arg1);
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory1 : CommonCommandFactory<object?> // <anonymous type: int id, string name>
        {
            internal static readonly CommandFactory1 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);
                ps[1].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "update customers set name = $1 -- @id in a comment\nwhere (id = $2::int or $2 is null) and note <> '@name' and tag <> $$@id$$";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg1 = p;
                }
                cmd.Parameters.Add(arg1);
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory2 : CommonCommandFactory<object?> // <anonymous type: int id>
        {
            internal static readonly CommandFactory2 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select * from customers where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory3 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory3 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select count(*) from customers where name = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory4 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory4 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select max(id) from customers where name = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory5 : CommonCommandFactory<object?> // <anonymous type: int id>
        {
            internal static readonly CommandFactory5 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "delete from customers where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory6 : CommonCommandFactory<object?> // <anonymous type: int id, CancellationToken cancellationToken>
        {
            internal static readonly CommandFactory6 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);

            }
            public override global::System.Threading.CancellationToken GetCancellationToken(object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                return typed.cancellationToken;
            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "delete from customers where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int), cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static global::System.Threading.CancellationToken GetNpgsqlCancellation(object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                return typed.cancellationToken;
            }

        }

        private sealed class CommandFactory7 : CommonCommandFactory<object?> // <anonymous type: string name, CancellationToken cancellationToken>
        {
            internal static readonly CommandFactory7 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)!, cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)!, cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override global::System.Threading.CancellationToken GetCancellationToken(object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)!, cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                return typed.cancellationToken;
            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "delete from customers where name = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)!, cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static global::System.Threading.CancellationToken GetNpgsqlCancellation(object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)!, cancellationToken = default(global::System.Threading.CancellationToken) }); // expected shape
                return typed.cancellationToken;
            }

        }

        private sealed class CommandFactory8 : CommonCommandFactory<object?> // <anonymous type: int id, string name>
        {
            internal static readonly CommandFactory8 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);
                ps[1].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlBatch CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var batch = connection.CreateBatch();
                batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                batch.Timeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int), name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg1 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("update a set x = $1 where id = $2");
                cmd.Parameters.Add(arg1);
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
                cmd = new global::Npgsql.NpgsqlBatchCommand("delete from b where id = $1");
                cmd.Parameters.Add(arg0.Clone());
                batch.BatchCommands.Add(cmd);
                return batch;
            }

        }

        private sealed class CommandFactory9 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory9 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlBatch CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var batch = connection.CreateBatch();
                batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                batch.Timeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("insert into a (name) values ($1)");
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
                cmd = new global::Npgsql.NpgsqlBatchCommand("select id from a where name = $1");
                cmd.Parameters.Add(arg0.Clone());
                batch.BatchCommands.Add(cmd);
                return batch;
            }

        }

        private sealed class CommandFactory10 : CommonCommandFactory<object?> // <anonymous type: int id>
        {
            internal static readonly CommandFactory10 Instance0 = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);

            }
            public override bool CanPrepare => true;

            public override global::System.Data.Common.DbCommand GetCommand(global::System.Data.Common.DbConnection connection,
                string sql, global::System.Data.CommandType commandType, object? args)
                 => TryReuseThreadStatic(ref Storage, sql, commandType, args, _cmdPool) ?? base.GetCommand(connection, sql, commandType, args);

            public override bool TryRecycle(global::System.Data.Common.DbCommand command) => TryRecycleThreadStatic(ref Storage, command, _cmdPool);
            private static readonly DbCommandCache _cmdPool = new();
            [global::System.ThreadStatic] // note this works correctly with ref
            private static global::System.Data.Common.DbCommand? Storage;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "delete from customers where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory11 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory11 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select id from customers where name = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory12 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory12 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlBatch CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var batch = connection.CreateBatch();
                batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                batch.Timeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, typed.name);
                    arg0 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("update a set x = 1 where name = $1");
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
                cmd = new global::Npgsql.NpgsqlBatchCommand("select id from a where name = $1");
                cmd.Parameters.Add(arg0.Clone());
                batch.BatchCommands.Add(cmd);
                return batch;
            }

        }

        private sealed class CommandFactory13 : CommonCommandFactory<global::Foo.Row>
        {
            internal static readonly CommandFactory13 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Big";
                p.DbType = global::System.Data.DbType.Int64;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Big);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);
                ps[1].Value = AsValue(args.Big);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static void AddNpgsql(global::Npgsql.NpgsqlBatch batch, global::Foo.Row args)
            {
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // Big
                    var p = new global::Npgsql.NpgsqlParameter<long>();
                    p.DbType = global::System.Data.DbType.Int64;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Big;
                    arg1 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("insert into t (id, big) values ($1, $2)");
                cmd.Parameters.Add(arg0);
                cmd.Parameters.Add(arg1);
                batch.BatchCommands.Add(cmd);
            }

        }

        private sealed class CommandFactory14 : CommonCommandFactory<object?> // <anonymous type: int a, long b>
        {
            internal static readonly CommandFactory14 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { a = default(int), b = default(long) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "a";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.a);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "b";
                p.DbType = global::System.Data.DbType.Int64;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.b);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { a = default(int), b = default(long) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.a);
                ps[1].Value = AsValue(typed.b);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static void AddNpgsql(global::Npgsql.NpgsqlBatch batch, object? args)
            {
                var typed = Cast(args, static () => new { a = default(int), b = default(long) }); // expected shape
                global::Npgsql.NpgsqlParameter arg0;
                { // a
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.a;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // b
                    var p = new global::Npgsql.NpgsqlParameter<long>();
                    p.DbType = global::System.Data.DbType.Int64;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = typed.b;
                    arg1 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("update t set big = $1 where id = $2");
                cmd.Parameters.Add(arg1);
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
                cmd = new global::Npgsql.NpgsqlBatchCommand("delete from u where id = $1");
                cmd.Parameters.Add(arg0.Clone());
                batch.BatchCommands.Add(cmd);
            }

        }

        private sealed class CommandFactory15 : CommonCommandFactory<global::Foo.Row>
        {
            internal static readonly CommandFactory15 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Big";
                p.DbType = global::System.Data.DbType.Int64;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Big);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);
                ps[1].Value = AsValue(args.Big);

            }
            public override bool CanPrepare => true;

        }

        private sealed class CommandFactory16 : CommonCommandFactory<global::Foo.Row>
        {
            internal static readonly CommandFactory16 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool CanPrepare => true;

        }

        private sealed class CommandFactory17 : CommonCommandFactory<object?> // <anonymous type: int[] ids, List<string> names>
        {
            internal static readonly CommandFactory17 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])!, names = default(global::System.Collections.Generic.List<string>)! }); // expected shape
                var ps = cmd.Parameters;
                #pragma warning disable CS0618 // list-expansion: this *is* the library usage
                global::Dapper.SqlMapper.PackListParameters(cmd.Command!, "ids", typed.ids);
                #pragma warning restore CS0618

                #pragma warning disable CS0618 // list-expansion: this *is* the library usage
                global::Dapper.SqlMapper.PackListParameters(cmd.Command!, "names", typed.names);
                #pragma warning restore CS0618

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])!, names = default(global::System.Collections.Generic.List<string>)! }); // expected shape
                var ps = cmd.Parameters;

            }

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select id from customers where id = any($1) and name <> all($2)";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { ids = default(int[])!, names = default(global::System.Collections.Generic.List<string>)! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0 = new global::Npgsql.NpgsqlParameter(); // ids: one array parameter
                arg0.Value = AsValue((object?)typed.ids);
                global::Npgsql.NpgsqlParameter arg1 = new global::Npgsql.NpgsqlParameter(); // names: one array parameter
                arg1.Value = AsValue((object?)typed.names);
                cmd.Parameters.Add(arg0);
                cmd.Parameters.Add(arg1);
                return cmd;
            }

        }

        private sealed class CommandFactory18 : CommonCommandFactory<object?> // <anonymous type: int[] ids>
        {
            internal static readonly CommandFactory18 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])! }); // expected shape
                var ps = cmd.Parameters;
                #pragma warning disable CS0618 // list-expansion: this *is* the library usage
                global::Dapper.SqlMapper.PackListParameters(cmd.Command!, "ids", typed.ids);
                #pragma warning restore CS0618

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])! }); // expected shape
                var ps = cmd.Parameters;

            }

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, object? args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select id from customers where id = any($1)";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                var typed = Cast(args, static () => new { ids = default(int[])! }); // expected shape
                global::Npgsql.NpgsqlParameter arg0 = new global::Npgsql.NpgsqlParameter(); // ids: one array parameter
                arg0.Value = AsValue((object?)typed.ids);
                cmd.Parameters.Add(arg0);
                return cmd;
            }

        }

        private sealed class CommandFactory19 : CommonCommandFactory<global::Foo.Row>
        {
            internal static readonly CommandFactory19 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Big";
                p.DbType = global::System.Data.DbType.Int64;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Big);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Flag";
                p.DbType = global::System.Data.DbType.Boolean;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Flag);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Amount";
                p.DbType = global::System.Data.DbType.Decimal;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Amount);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Ratio";
                p.DbType = global::System.Data.DbType.Double;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Ratio);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Key";
                p.DbType = global::System.Data.DbType.Guid;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Key);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "When";
                p.DbType = global::System.Data.DbType.DateTime;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.When);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "At";
                p.DbType = global::System.Data.DbType.DateTimeOffset;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.At);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Span";
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Span);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Maybe";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Maybe);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Kind";
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Kind);
                ps.Add(p);

                p = cmd.CreateParameter();
                p.ParameterName = "Name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, args.Name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Row args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);
                ps[1].Value = AsValue(args.Big);
                ps[2].Value = AsValue(args.Flag);
                ps[3].Value = AsValue(args.Amount);
                ps[4].Value = AsValue(args.Ratio);
                ps[5].Value = AsValue(args.Key);
                ps[6].Value = AsValue(args.When);
                ps[7].Value = AsValue(args.At);
                ps[8].Value = AsValue(args.Span);
                ps[9].Value = AsValue(args.Maybe);
                ps[10].Value = AsValue(args.Kind);
                ps[11].Value = AsValue(args.Name);

            }

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Row args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "insert into t values ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12)";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlParameter arg1;
                { // Big
                    var p = new global::Npgsql.NpgsqlParameter<long>();
                    p.DbType = global::System.Data.DbType.Int64;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Big;
                    arg1 = p;
                }
                global::Npgsql.NpgsqlParameter arg2;
                { // Flag
                    var p = new global::Npgsql.NpgsqlParameter<bool>();
                    p.DbType = global::System.Data.DbType.Boolean;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Flag;
                    arg2 = p;
                }
                global::Npgsql.NpgsqlParameter arg3;
                { // Amount
                    var p = new global::Npgsql.NpgsqlParameter<decimal>();
                    p.DbType = global::System.Data.DbType.Decimal;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Amount;
                    arg3 = p;
                }
                global::Npgsql.NpgsqlParameter arg4;
                { // Ratio
                    var p = new global::Npgsql.NpgsqlParameter<double>();
                    p.DbType = global::System.Data.DbType.Double;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Ratio;
                    arg4 = p;
                }
                global::Npgsql.NpgsqlParameter arg5;
                { // Key
                    var p = new global::Npgsql.NpgsqlParameter<global::System.Guid>();
                    p.DbType = global::System.Data.DbType.Guid;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Key;
                    arg5 = p;
                }
                global::Npgsql.NpgsqlParameter arg6;
                { // When
                    var p = new global::Npgsql.NpgsqlParameter<global::System.DateTime>();
                    p.DbType = global::System.Data.DbType.DateTime;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.When;
                    arg6 = p;
                }
                global::Npgsql.NpgsqlParameter arg7;
                { // At
                    var p = new global::Npgsql.NpgsqlParameter<global::System.DateTimeOffset>();
                    p.DbType = global::System.Data.DbType.DateTimeOffset;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.At;
                    arg7 = p;
                }
                global::Npgsql.NpgsqlParameter arg8;
                { // Span
                    var p = new global::Npgsql.NpgsqlParameter<global::System.TimeSpan>();
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Span;
                    arg8 = p;
                }
                global::Npgsql.NpgsqlParameter arg9;
                { // Maybe
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.Value = AsValue(args.Maybe);
                    arg9 = p;
                }
                global::Npgsql.NpgsqlParameter arg10;
                { // Kind
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.Value = AsValue(args.Kind);
                    arg10 = p;
                }
                global::Npgsql.NpgsqlParameter arg11;
                { // Name
                    var p = new global::Npgsql.NpgsqlParameter();
                    p.DbType = global::System.Data.DbType.String;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    SetValueWithDefaultSize(p, args.Name);
                    arg11 = p;
                }
                cmd.Parameters.Add(arg0);
                cmd.Parameters.Add(arg1);
                cmd.Parameters.Add(arg2);
                cmd.Parameters.Add(arg3);
                cmd.Parameters.Add(arg4);
                cmd.Parameters.Add(arg5);
                cmd.Parameters.Add(arg6);
                cmd.Parameters.Add(arg7);
                cmd.Parameters.Add(arg8);
                cmd.Parameters.Add(arg9);
                cmd.Parameters.Add(arg10);
                cmd.Parameters.Add(arg11);
                return cmd;
            }

        }

        private sealed class CommandFactory20 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory20 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Counted args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "update t set x = 1 where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory21 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory21 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Counted args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "select count(*) from t where id = $1";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory22 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory22 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Counted args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "update t set x = 1 where id = $1 returning id";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory23 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory23 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlBatch CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Counted args)
            {
                var batch = connection.CreateBatch();
                batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                batch.Timeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("update t set x = 1 where id = $1");
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
                cmd = new global::Npgsql.NpgsqlBatchCommand("select $1");
                cmd.Parameters.Add(arg0.Clone());
                batch.BatchCommands.Add(cmd);
                return batch;
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory24 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory24 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static global::Npgsql.NpgsqlCommand CreateNpgsql(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, global::Foo.Counted args)
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = "delete from t where id = $1 returning id";
                cmd.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
                cmd.CommandTimeout = commandTimeout.GetValueOrDefault();
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                cmd.Parameters.Add(arg0);
                return cmd;
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory25 : CommonCommandFactory<global::Foo.Counted>
        {
            internal static readonly CommandFactory25 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "Id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(args.Id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args)
            {
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(args.Id);

            }
            public override bool RequirePostProcess => true;

            public override void PostProcess(in global::Dapper.UnifiedCommand cmd, global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
                base.PostProcess(in cmd, args, rowCount);

            }
            public override bool CanPrepare => true;

            // Npgsql: native $n SQL, unnamed parameters; sent as-is
            internal static void AddNpgsql(global::Npgsql.NpgsqlBatch batch, global::Foo.Counted args)
            {
                global::Npgsql.NpgsqlParameter arg0;
                { // Id
                    var p = new global::Npgsql.NpgsqlParameter<int>();
                    p.DbType = global::System.Data.DbType.Int32;
                    p.Direction = global::System.Data.ParameterDirection.Input;
                    p.TypedValue = args.Id;
                    arg0 = p;
                }
                global::Npgsql.NpgsqlBatchCommand cmd;
                cmd = new global::Npgsql.NpgsqlBatchCommand("update t set x = 1 where id = $1");
                cmd.Parameters.Add(arg0);
                batch.BatchCommands.Add(cmd);
            }

            internal static void SetNpgsqlRowCount(global::Foo.Counted args, int rowCount)
            {
                args.Rows = rowCount;
            }

        }

        private sealed class CommandFactory26 : CommonCommandFactory<object?> // <anonymous type: int[] ids>
        {
            internal static readonly CommandFactory26 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])! }); // expected shape
                var ps = cmd.Parameters;
                #pragma warning disable CS0618 // list-expansion: this *is* the library usage
                global::Dapper.SqlMapper.PackListParameters(cmd.Command!, "ids", typed.ids);
                #pragma warning restore CS0618

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { ids = default(int[])! }); // expected shape
                var ps = cmd.Parameters;

            }

        }

        private sealed class CommandFactory27 : CommonCommandFactory<object>
        {
            internal static readonly CommandFactory27 Instance = new();
            public override bool CanPrepare => true;

        }

        private sealed class CommandFactory28 : CommonCommandFactory<object?> // <anonymous type: string name>
        {
            internal static readonly CommandFactory28 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "name";
                p.DbType = global::System.Data.DbType.String;
                p.Direction = global::System.Data.ParameterDirection.Input;
                SetValueWithDefaultSize(p, typed.name);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { name = default(string)! }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.name);

            }
            public override bool CanPrepare => true;

        }

        private sealed class CommandFactory29 : CommonCommandFactory<object?> // <anonymous type: int id>
        {
            internal static readonly CommandFactory29 Instance = new();
            public override void AddParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                global::System.Data.Common.DbParameter p;
                p = cmd.CreateParameter();
                p.ParameterName = "id";
                p.DbType = global::System.Data.DbType.Int32;
                p.Direction = global::System.Data.ParameterDirection.Input;
                p.Value = AsValue(typed.id);
                ps.Add(p);

            }
            public override void UpdateParameters(in global::Dapper.UnifiedCommand cmd, object? args)
            {
                var typed = Cast(args, static () => new { id = default(int) }); // expected shape
                var ps = cmd.Parameters;
                ps[0].Value = AsValue(typed.id);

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
namespace Dapper.Aot.Generated
{
    /// <summary>
    /// Runs commands built at compile time for Npgsql: native $n SQL with unnamed parameters,
    /// one <c>NpgsqlCommand</c> per statement, or an <c>NpgsqlBatch</c> for several. Same contract
    /// as the named path: open the connection if closed, and close it again afterwards; read with
    /// sequential access, and drain any further results.
    /// </summary>
#if !DAPPERAOT_INTERNAL
    file
#endif
    static class NpgsqlHelpers
    {
        private static bool OpenIfClosed(global::Npgsql.NpgsqlConnection connection)
        {
            if (connection.State == global::System.Data.ConnectionState.Open) return false;
            connection.Open();
            return true;
        }

        private static async global::System.Threading.Tasks.Task<bool> OpenIfClosedAsync(global::Npgsql.NpgsqlConnection connection, global::System.Threading.CancellationToken cancellationToken)
        {
            if (connection.State == global::System.Data.ConnectionState.Open) return false;
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }

        // one statement: NpgsqlCommand

        public static int Execute(global::Npgsql.NpgsqlCommand command, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                var result = command.ExecuteNonQuery();
                rowCount?.Invoke(result);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteAsync(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                var result = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                rowCount?.Invoke(result);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static object? ExecuteScalar(global::Npgsql.NpgsqlCommand command, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                var result = command.ExecuteScalar();
                rowCount?.Invoke(-1); // as today
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<object?> ExecuteScalarAsync(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                rowCount?.Invoke(-1); // as today
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TValue ExecuteScalar<TValue>(global::Npgsql.NpgsqlCommand command, global::System.Action<int>? rowCount = null)
            => global::Dapper.CommandFactory.Parse<TValue>(ExecuteScalar(command, rowCount));

        public static async global::System.Threading.Tasks.Task<TValue> ExecuteScalarAsync<TValue>(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
            => global::Dapper.CommandFactory.Parse<TValue>(await ExecuteScalarAsync(command, cancellationToken, rowCount).ConfigureAwait(false));

        public static global::System.Collections.Generic.List<TRow> QueryBuffered<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, int rowCountHint = 0, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var results = rowFactory.ReadBuffered(reader, rowCountHint);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<TRow>> QueryBufferedAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, int rowCountHint = 0, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var results = await rowFactory.ReadBufferedAsync(reader, rowCountHint, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QueryFirst<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirst(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QueryFirstAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QueryFirstOrDefault<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirstOrDefault(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QueryFirstOrDefaultAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QuerySingle<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingle(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QuerySingleAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QuerySingleOrDefault<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingleOrDefault(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QuerySingleOrDefaultAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        // several statements: NpgsqlBatch

        public static int Execute(global::Npgsql.NpgsqlBatch command, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                var result = command.ExecuteNonQuery();
                rowCount?.Invoke(result);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteAsync(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                var result = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                rowCount?.Invoke(result);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static object? ExecuteScalar(global::Npgsql.NpgsqlBatch command, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                var result = command.ExecuteScalar();
                rowCount?.Invoke(-1); // as today
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<object?> ExecuteScalarAsync(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                rowCount?.Invoke(-1); // as today
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TValue ExecuteScalar<TValue>(global::Npgsql.NpgsqlBatch command, global::System.Action<int>? rowCount = null)
            => global::Dapper.CommandFactory.Parse<TValue>(ExecuteScalar(command, rowCount));

        public static async global::System.Threading.Tasks.Task<TValue> ExecuteScalarAsync<TValue>(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
            => global::Dapper.CommandFactory.Parse<TValue>(await ExecuteScalarAsync(command, cancellationToken, rowCount).ConfigureAwait(false));

        public static global::System.Collections.Generic.List<TRow> QueryBuffered<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, int rowCountHint = 0, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var results = rowFactory.ReadBuffered(reader, rowCountHint);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<TRow>> QueryBufferedAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, int rowCountHint = 0, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var results = await rowFactory.ReadBufferedAsync(reader, rowCountHint, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QueryFirst<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirst(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QueryFirstAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QueryFirstOrDefault<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirstOrDefault(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QueryFirstOrDefaultAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QuerySingle<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingle(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QuerySingleAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QuerySingleOrDefault<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingleOrDefault(reader);
                while (reader.NextResult()) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QuerySingleOrDefaultAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, global::System.Action<int>? rowCount = null)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(reader.RecordsAffected);
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        // unbuffered (one statement): as today, the command is built, and the connection opened, on the
        // first MoveNext rather than at the call; the args are read then

        public static global::System.Collections.Generic.IEnumerable<TRow> QueryUnbuffered<TArgs, TRow>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, TArgs args,
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlCommand> create, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<TArgs, int>? rowCount = null)
        {
            global::Npgsql.NpgsqlCommand? command = null;
            var close = false;
            try
            {
                command = create(connection, transaction, commandTimeout, args);
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                foreach (var row in rowFactory.ReadUnbuffered(reader))
                {
                    yield return row;
                }
                while (reader.NextResult()) { }
                rowCount?.Invoke(args, reader.RecordsAffected);
            }
            finally
            {
                command?.Dispose();
                if (close) connection.Close();
            }
        }

        /// <param name="argsToken">The args' own token member, if any: used when the consumer passes none (as today).</param>
        public static async global::System.Collections.Generic.IAsyncEnumerable<TRow> QueryUnbufferedAsync<TArgs, TRow>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, TArgs args,
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlCommand> create, global::Dapper.RowFactory<TRow> rowFactory,
            global::System.Threading.CancellationToken argsToken, global::System.Action<TArgs, int>? rowCount = null, [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
        {
            if (!cancellationToken.CanBeCanceled) cancellationToken = argsToken;
            global::Npgsql.NpgsqlCommand? command = null;
            var close = false;
            try
            {
                command = create(connection, transaction, commandTimeout, args);
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                await foreach (var row in global::System.Threading.Tasks.TaskAsyncEnumerableExtensions.ConfigureAwait(rowFactory.ReadUnbufferedAsync(reader, cancellationToken), false))
                {
                    yield return row;
                }
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(args, reader.RecordsAffected);
            }
            finally
            {
                command?.Dispose();
                if (close) connection.Close();
            }
        }

        // unbuffered (several statements): as today, the command is built, and the connection opened, on the
        // first MoveNext rather than at the call; the args are read then

        public static global::System.Collections.Generic.IEnumerable<TRow> QueryUnbuffered<TArgs, TRow>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, TArgs args,
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlBatch> create, global::Dapper.RowFactory<TRow> rowFactory, global::System.Action<TArgs, int>? rowCount = null)
        {
            global::Npgsql.NpgsqlBatch? command = null;
            var close = false;
            try
            {
                command = create(connection, transaction, commandTimeout, args);
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                foreach (var row in rowFactory.ReadUnbuffered(reader))
                {
                    yield return row;
                }
                while (reader.NextResult()) { }
                rowCount?.Invoke(args, reader.RecordsAffected);
            }
            finally
            {
                command?.Dispose();
                if (close) connection.Close();
            }
        }

        /// <param name="argsToken">The args' own token member, if any: used when the consumer passes none (as today).</param>
        public static async global::System.Collections.Generic.IAsyncEnumerable<TRow> QueryUnbufferedAsync<TArgs, TRow>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout, TArgs args,
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlBatch> create, global::Dapper.RowFactory<TRow> rowFactory,
            global::System.Threading.CancellationToken argsToken, global::System.Action<TArgs, int>? rowCount = null, [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
        {
            if (!cancellationToken.CanBeCanceled) cancellationToken = argsToken;
            global::Npgsql.NpgsqlBatch? command = null;
            var close = false;
            try
            {
                command = create(connection, transaction, commandTimeout, args);
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                await foreach (var row in global::System.Threading.Tasks.TaskAsyncEnumerableExtensions.ConfigureAwait(rowFactory.ReadUnbufferedAsync(reader, cancellationToken), false))
                {
                    yield return row;
                }
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                rowCount?.Invoke(args, reader.RecordsAffected);
            }
            finally
            {
                command?.Dispose();
                if (close) connection.Close();
            }
        }

        /// <summary>Each item's row count: what its own commands affected, as today's batch path reports per item.</summary>
        private static void PostProcessMulti<TArgs>(global::Npgsql.NpgsqlBatch batch, global::System.Collections.Generic.List<(TArgs Value, int Start)> items,
            global::System.Action<TArgs, int> rowCount)
        {
            var commands = batch.BatchCommands;
            for (int i = 0; i < items.Count; i++)
            {
                int end = i + 1 < items.Count ? items[i + 1].Start : commands.Count;
                int rows = -1; // none affected rows: as DbBatchCommand.RecordsAffected
                for (int j = items[i].Start; j < end; j++)
                {
                    var affected = commands[j].RecordsAffected;
                    if (affected >= 0) rows = rows < 0 ? affected : rows + affected;
                }
                rowCount(items[i].Value, rows);
            }
        }

        // multi-exec: the whole list as one batch, as today's path on net6+ (one DbBatch, so
        // all-or-nothing); nothing to do for an empty or null list, and no connection touched

        public static int ExecuteMulti<TArgs>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout,
            global::System.Collections.Generic.IEnumerable<TArgs>? values, global::System.Action<global::Npgsql.NpgsqlBatch, TArgs> add, global::System.Action<TArgs, int>? rowCount = null)
        {
            if (values is null) return 0;
            using var batch = connection.CreateBatch(); // recycled by the connection, where a constructor allocates anew
            batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
            batch.Timeout = commandTimeout.GetValueOrDefault(); // as the single-command arm (#229)
            // with a row-count member, remember each item and where its commands start
            global::System.Collections.Generic.List<(TArgs Value, int Start)>? items = rowCount is null ? null : new();
            foreach (var value in values)
            {
                items?.Add((value, batch.BatchCommands.Count));
                add(batch, value);
            }
            if (batch.BatchCommands.Count == 0) return 0;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                var result = batch.ExecuteNonQuery();
                if (items is not null) PostProcessMulti(batch, items, rowCount!);
                return result;
            }
            finally
            {
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteMultiAsync<TArgs>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout,
            global::System.Collections.Generic.IEnumerable<TArgs>? values, global::System.Action<global::Npgsql.NpgsqlBatch, TArgs> add, global::System.Threading.CancellationToken cancellationToken, global::System.Action<TArgs, int>? rowCount = null)
        {
            if (values is null) return 0;
            using var batch = connection.CreateBatch(); // recycled by the connection, where a constructor allocates anew
            batch.Transaction = (global::Npgsql.NpgsqlTransaction?)transaction;
            batch.Timeout = commandTimeout.GetValueOrDefault(); // as the single-command arm (#229)
            // with a row-count member, remember each item and where its commands start
            global::System.Collections.Generic.List<(TArgs Value, int Start)>? items = rowCount is null ? null : new();
            foreach (var value in values)
            {
                items?.Add((value, batch.BatchCommands.Count));
                add(batch, value);
            }
            if (batch.BatchCommands.Count == 0) return 0;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                var result = await batch.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                if (items is not null) PostProcessMulti(batch, items, rowCount!);
                return result;
            }
            finally
            {
                if (close) connection.Close();
            }
        }
    }
}
