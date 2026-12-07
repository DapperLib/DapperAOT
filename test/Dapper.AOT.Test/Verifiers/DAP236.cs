using Dapper.CodeAnalysis;
using System.Threading.Tasks;
using Xunit;
using Diagnostics = Dapper.CodeAnalysis.DapperAnalyzer.Diagnostics;
namespace Dapper.AOT.Test.Verifiers;

public class DAP236 : Verifier<DapperAnalyzer>
{
    // members named only inside a string or comment are not referenced by the SQL, so they are not
    // bound, and there is nothing to warn about (before the shared lexer, both were bound, and warned)
    [Fact]
    public Task UnusedParameter() => CSVerifyAsync(""""
        using Dapper;
        using System.Data;
        using System.Data.Common;
        
        [DapperAot]
        class HasUnusedParameter
        {
            void SomeMethod(DbConnection conn)
                => conn.Execute({|#0:"""
                insert SomeTable(Id, Name)
                values (@a, '@b'); -- @c
                """|}, this);

            public int A {get;set;} // used
            public int B {get;set;} // mentioned in string literal: not bound
            public int C {get;set;} // mentioned in comment: not bound
            public int D {get;set;} // not used
        }
        """", DefaultConfig, []);

}