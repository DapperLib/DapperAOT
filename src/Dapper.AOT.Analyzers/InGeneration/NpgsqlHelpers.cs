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
    }
}
