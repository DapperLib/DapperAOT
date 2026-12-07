namespace Dapper.AOT.Test.Integration.Executables.Models;

public class NpgsqlRewriteRow
{
    public const string TableName = "npgsqlRewriteRow";

    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
}

public sealed record NpgsqlRewriteResult(int Inserted, NpgsqlRewriteRow Row, int BatchAffected, int Count,
    NpgsqlRewriteRow? Missing, string? AsyncName, int AsyncCount, string? Typed, string? Lists, string? Cancelled, string? Unbuffered, string? Multi);
