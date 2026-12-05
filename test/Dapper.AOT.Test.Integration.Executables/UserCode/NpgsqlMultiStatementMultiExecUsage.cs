using System.Data;
using Dapper.AOT.Test.Integration.Executables.Models;

namespace Dapper.AOT.Test.Integration.Executables.UserCode;

/// <summary>Multi-exec with several statements per item.</summary>
[DapperAot]
public class NpgsqlMultiStatementMultiExecUsage : IExecutable<int>
{
    public int Execute(IDbConnection connection) => connection.Execute(
        $"update {NpgsqlRewriteRow.TableName} set note = @note where id = @id; update {NpgsqlRewriteRow.TableName} set name = upper(name) where id = @id",
        new[] { new { id = 1, note = "a" }, new { id = 2, note = "b" } });
}
