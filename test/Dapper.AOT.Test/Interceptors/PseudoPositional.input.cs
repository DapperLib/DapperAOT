using Dapper;
using System.Collections.Generic;
using System.Data.Common;

[module: DapperAot]

public static class PseudoPositional
{
    // ?name? becomes ?, at build time, and the parameters are added in the order the SQL uses
    // them (not member order); the unused member is not added
    public static void Query(DbConnection connection)
        => connection.QuerySingle<int>(
            "select Id from Users where B = ?b? and A = ?a? and C = '?c?'",
            new { a = 1, b = 2, c = 3, unused = 4 });

    // with a literal too; and a ?name? naming no parameter is left as written
    public static void WithLiteral(DbConnection connection, int id, int kind)
        => connection.Execute("delete from t where id = ?id? and kind = {=kind} and z = ?nope?", new { id, kind });

    // multi-exec: each row updates its parameters in place, by position
    public static void Many(DbConnection connection, List<Row> rows)
        => connection.Execute("insert into t (name, id) values (?Name?, ?Id?)", rows);

    // left to vanilla Dapper: a repeat (vanilla throws), a list (vanilla's expansion renames by
    // position), and a named reference mixed in (vanilla drops it)
    public static void Repeat(DbConnection connection, int id)
        => connection.Execute("delete from t where id = ?id? or parent = ?id?", new { id });
    public static void List(DbConnection connection, int[] ids)
        => connection.Execute("delete from t where id in ?ids?", new { ids });
    public static void Mixed(DbConnection connection, int id, int kind)
        => connection.Execute("delete from t where id = ?id? and kind = @kind", new { id, kind });

    public class Row { public int Id { get; set; } public string Name { get; set; } = ""; }
}
