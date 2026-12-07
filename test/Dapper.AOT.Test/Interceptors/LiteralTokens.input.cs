using Dapper;
using System.Collections.Generic;
using System.Data.Common;

[module: DapperAot]

public static class LiteralTokens
{
    public static void Query(DbConnection connection)
        => connection.QuerySingle<int>(
            "select Id from Users where UserTypeId = {=Admin} and A = @a",
            new { Admin = 1, a = 2 });

    // {=name} is spliced at build time: bool as 1/0, numbers invariant, anything else through
    // SqlMapper.Format; a token inside a string or comment is left alone
    public static void Shapes(DbConnection connection, bool flag, Kind kind, int? maybe, int[] ids)
        => connection.Execute(
            "update t set x = {=flag}, note = '{=flag}' where kind = {=kind} and (y = {=maybe} or id in {=ids}) -- {=kind}",
            new { flag, kind, maybe, ids });

    // a token naming no member stays as written, as in vanilla Dapper
    public static void Unknown(DbConnection connection, int id)
        => connection.Execute("delete from t where id = {=id} and z = {=nope}", new { id });

    // multi-exec: each row writes its own text
    public static void Many(DbConnection connection, List<Row> rows)
        => connection.Execute("insert into t (id) values ({=Id})", rows);

    // SQL only known at run time: the factory finds and formats the tokens itself
    public static void RunTime(DbConnection connection, string sql, int id, string name)
        => connection.Execute(sql, new { id, name });

    public enum Kind { A, B }
    public class Row { public int Id { get; set; } }
}
