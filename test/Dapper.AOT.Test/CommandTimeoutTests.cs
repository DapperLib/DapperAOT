using System;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Data.Common;
using Xunit;

namespace Dapper.AOT.Test;

public class CommandTimeoutTests
{
    [Fact]
    public void NegativeTimeoutKeepsTheSqliteConnectionDefault()
    {
        using var connection = new SqliteConnection("Data Source=:memory:;Default Timeout=7");
        connection.Open();

        var factory = new CapturingCommandFactory();
        using var reader = DapperAotExtensions.Command<object>(connection, null, "select 1", CommandType.Text, -1, factory).ExecuteReader(null);

        Assert.Equal(7, factory.Command.CommandTimeout);
    }

    [Fact]
    public void NegativeTimeoutKeepsTheSqlClientConnectionDefault()
    {
        // The command is configured before it is executed, so the assertion holds without a server to talk to.
        using var connection = new SqlConnection("Server=tcp:127.0.0.1,1;Connect Timeout=1;Command Timeout=2");

        var factory = new CapturingCommandFactory();
        Assert.ThrowsAny<Exception>(() =>
        {
            using var reader = DapperAotExtensions.Command<object>(connection, null, "select 1", CommandType.Text, -1, factory).ExecuteReader(null);
        });

        Assert.Equal(2, factory.Command.CommandTimeout);
    }

    [Fact]
    public void ZeroTimeoutStillMeansNoLimit()
    {
        using var connection = new SqliteConnection("Data Source=:memory:;Default Timeout=7");
        connection.Open();

        var factory = new CapturingCommandFactory();
        using var reader = DapperAotExtensions.Command<object>(connection, null, "select 1", CommandType.Text, 0, factory).ExecuteReader(null);

        Assert.Equal(0, factory.Command.CommandTimeout);
    }

    private sealed class CapturingCommandFactory : CommandFactory<object>
    {
        public DbCommand Command { get; private set; }

        public override DbCommand GetCommand(DbConnection connection, string sql, CommandType commandType, object args)
        {
            Command = base.GetCommand(connection, sql, commandType, args);
            return Command;
        }
    }
}
