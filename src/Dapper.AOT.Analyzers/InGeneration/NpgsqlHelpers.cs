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

        public static int Execute(global::Npgsql.NpgsqlCommand command)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                return command.ExecuteNonQuery();
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteAsync(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static object? ExecuteScalar(global::Npgsql.NpgsqlCommand command)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                return command.ExecuteScalar();
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<object?> ExecuteScalarAsync(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                return await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TValue ExecuteScalar<TValue>(global::Npgsql.NpgsqlCommand command)
            => global::Dapper.CommandFactory.Parse<TValue>(ExecuteScalar(command));

        public static async global::System.Threading.Tasks.Task<TValue> ExecuteScalarAsync<TValue>(global::Npgsql.NpgsqlCommand command, global::System.Threading.CancellationToken cancellationToken)
            => global::Dapper.CommandFactory.Parse<TValue>(await ExecuteScalarAsync(command, cancellationToken).ConfigureAwait(false));

        public static global::System.Collections.Generic.List<TRow> QueryBuffered<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, int rowCountHint = 0)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var results = rowFactory.ReadBuffered(reader, rowCountHint);
                while (reader.NextResult()) { }
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<TRow>> QueryBufferedAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, int rowCountHint = 0)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var results = await rowFactory.ReadBufferedAsync(reader, rowCountHint, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QueryFirst<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirst(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QueryFirstAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QueryFirstOrDefault<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirstOrDefault(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QueryFirstOrDefaultAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QuerySingle<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingle(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QuerySingleAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QuerySingleOrDefault<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingleOrDefault(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QuerySingleOrDefaultAsync<TRow>(global::Npgsql.NpgsqlCommand command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        // several statements: NpgsqlBatch

        public static int Execute(global::Npgsql.NpgsqlBatch command)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                return command.ExecuteNonQuery();
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteAsync(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static object? ExecuteScalar(global::Npgsql.NpgsqlBatch command)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                return command.ExecuteScalar();
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<object?> ExecuteScalarAsync(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                return await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TValue ExecuteScalar<TValue>(global::Npgsql.NpgsqlBatch command)
            => global::Dapper.CommandFactory.Parse<TValue>(ExecuteScalar(command));

        public static async global::System.Threading.Tasks.Task<TValue> ExecuteScalarAsync<TValue>(global::Npgsql.NpgsqlBatch command, global::System.Threading.CancellationToken cancellationToken)
            => global::Dapper.CommandFactory.Parse<TValue>(await ExecuteScalarAsync(command, cancellationToken).ConfigureAwait(false));

        public static global::System.Collections.Generic.List<TRow> QueryBuffered<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, int rowCountHint = 0)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var results = rowFactory.ReadBuffered(reader, rowCountHint);
                while (reader.NextResult()) { }
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<TRow>> QueryBufferedAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken, int rowCountHint = 0)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var results = await rowFactory.ReadBufferedAsync(reader, rowCountHint, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return results;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QueryFirst<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirst(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QueryFirstAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QueryFirstOrDefault<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadFirstOrDefault(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QueryFirstOrDefaultAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadFirstOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow QuerySingle<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingle(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow> QuerySingleAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static TRow? QuerySingleOrDefault<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                using var reader = command.ExecuteReader(global::System.Data.CommandBehavior.SequentialAccess);
                var result = rowFactory.ReadSingleOrDefault(reader);
                while (reader.NextResult()) { }
                return result;
            }
            finally
            {
                command.Dispose();
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<TRow?> QuerySingleOrDefaultAsync<TRow>(global::Npgsql.NpgsqlBatch command, global::Dapper.RowFactory<TRow> rowFactory, global::System.Threading.CancellationToken cancellationToken)
        {
            var connection = command.Connection!;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                using var reader = await command.ExecuteReaderAsync(global::System.Data.CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
                var result = await rowFactory.ReadSingleOrDefaultAsync(reader, cancellationToken).ConfigureAwait(false);
                while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) { }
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
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlCommand> create, global::Dapper.RowFactory<TRow> rowFactory)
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
            global::System.Threading.CancellationToken argsToken, [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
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
            global::System.Func<global::Npgsql.NpgsqlConnection, global::System.Data.IDbTransaction?, int?, TArgs, global::Npgsql.NpgsqlBatch> create, global::Dapper.RowFactory<TRow> rowFactory)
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
            global::System.Threading.CancellationToken argsToken, [global::System.Runtime.CompilerServices.EnumeratorCancellation] global::System.Threading.CancellationToken cancellationToken = default)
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
            }
            finally
            {
                command?.Dispose();
                if (close) connection.Close();
            }
        }

        // multi-exec: the whole list as one batch, as today's path on net6+ (one DbBatch, so
        // all-or-nothing); nothing to do for an empty or null list, and no connection touched

        public static int ExecuteMulti<TArgs>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout,
            global::System.Collections.Generic.IEnumerable<TArgs>? values, global::System.Action<global::Npgsql.NpgsqlBatch, TArgs> add)
        {
            if (values is null) return 0;
            using var batch = new global::Npgsql.NpgsqlBatch(connection, (global::Npgsql.NpgsqlTransaction?)transaction);
            batch.Timeout = commandTimeout.GetValueOrDefault(); // as the single-command arm (#229)
            foreach (var value in values) add(batch, value);
            if (batch.BatchCommands.Count == 0) return 0;
            var close = false;
            try
            {
                close = OpenIfClosed(connection);
                return batch.ExecuteNonQuery();
            }
            finally
            {
                if (close) connection.Close();
            }
        }

        public static async global::System.Threading.Tasks.Task<int> ExecuteMultiAsync<TArgs>(global::Npgsql.NpgsqlConnection connection, global::System.Data.IDbTransaction? transaction, int? commandTimeout,
            global::System.Collections.Generic.IEnumerable<TArgs>? values, global::System.Action<global::Npgsql.NpgsqlBatch, TArgs> add, global::System.Threading.CancellationToken cancellationToken)
        {
            if (values is null) return 0;
            using var batch = new global::Npgsql.NpgsqlBatch(connection, (global::Npgsql.NpgsqlTransaction?)transaction);
            batch.Timeout = commandTimeout.GetValueOrDefault(); // as the single-command arm (#229)
            foreach (var value in values) add(batch, value);
            if (batch.BatchCommands.Count == 0) return 0;
            var close = false;
            try
            {
                close = await OpenIfClosedAsync(connection, cancellationToken).ConfigureAwait(false);
                return await batch.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                if (close) connection.Close();
            }
        }
    }
}
