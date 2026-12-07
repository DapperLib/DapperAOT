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
