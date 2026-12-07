using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Dapper.AOT.Test.Integration.Executables;
using Dapper.AOT.Test.Integration.Executables.Recording;
using Dapper.AOT.Test.Integration.Helpers;
using Dapper.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.Data.SqlClient;
using Xunit;

namespace Dapper.AOT.Test.Integration.Setup;

public abstract class IntegrationTestsBase
{
    private const string UserCodeFileName = "UserCode.cs";
    static readonly CSharpParseOptions InterceptorSupportedParseOptions = new CSharpParseOptions(LanguageVersion.Preview)
        .WithFeatures(new[]
        {
            new KeyValuePair<string, string>("InterceptorsPreviewNamespaces", "$(InterceptorsPreviewNamespaces);Dapper.AOT"),
            new KeyValuePair<string, string>("InterceptorsNamespaces", "$(InterceptorsNamespaces);Dapper.AOT"),
        });

    protected readonly IDbConnection DbConnection;

    protected IntegrationTestsBase(PostgresqlFixture fixture)
    {
        DbConnection = fixture.NpgsqlConnection;
        SetupDatabase(DbConnection);
    }

    protected virtual void SetupDatabase(IDbConnection dbConnection)
    {
    }
    
    /// <summary>The generated source from the last <see cref="ExecuteInterceptedUserCode"/>.</summary>
    protected string GeneratedCode { get; private set; } = "";

    protected TResult ExecuteInterceptedUserCode<TExecutable, TResult>(IDbConnection dbConnection,
        IReadOnlyDictionary<string, string>? globalOptions = null)
    {
        var userSourceCode = ReadUserSourceCode<TExecutable>();
        
        var inputCompilation = CSharpCompilation.Create(
            assemblyName: "Test.dll",
            syntaxTrees: [ Parse(UserCodeFileName, userSourceCode) ],
            references: [
                // dotnet System.Runtime
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location),
                
                // Dapper and Dapper.AOT
                MetadataReference.CreateFromFile(typeof(Dapper.SqlMapper).Assembly.Location), // Dapper
                MetadataReference.CreateFromFile(typeof(Dapper.CommandFactory).Assembly.Location), // Dapper.AOT
                
                // user code
                MetadataReference.CreateFromFile(typeof(Dapper.AOT.Test.Integration.Executables.UserCode.DbStringUsage).Assembly.Location), // Dapper.AOT.Test.Integration.Executables
                
                // dependencies
                MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(System.Data.Common.DbConnection).Assembly.Location), // System.Data.Common
                MetadataReference.CreateFromFile(typeof(Npgsql.NpgsqlConnection).Assembly.Location), // Npgsql, for its build-time rewrite
                MetadataReference.CreateFromFile(typeof(System.ComponentModel.Component).Assembly.Location), // NpgsqlCommand is a Component
                
                // Additional stuff required by Dapper.AOT generators
                MetadataReference.CreateFromFile(Assembly.Load("System.Collections").Location), // System.Collections
                MetadataReference.CreateFromFile(Assembly.Load("System.Collections.Immutable").Location), // System.Collections.Immutable
            ],
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var interceptorRecorder = new ExceptedCodeInterceptorRecorder<TExecutable>(UserCodeFileName);
        InterceptorRecorderResolver.Register(interceptorRecorder);
        
        var generator = new DapperInterceptorGenerator(withInterceptionRecording: true);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new[] { generator.AsSourceGenerator() }, parseOptions: InterceptorSupportedParseOptions,
            optionsProvider: globalOptions is null ? null : new GlobalOptionsProvider(globalOptions));
        _ = driver.RunGeneratorsAndUpdateCompilation(inputCompilation, out var outputCompilation, out var diagnostics);
        GeneratedCode = string.Concat(outputCompilation.SyntaxTrees.Skip(1).Select(static tree => tree.ToString()));
        
        var assembly = outputCompilation.CompileToAssembly();
        var type = assembly.GetTypes().Single(t => t.FullName == typeof(TExecutable).FullName);
        var executableInstance = Activator.CreateInstance(type);
        var mainMethod = type.GetMethod(nameof(IExecutable<TExecutable>.Execute), BindingFlags.Public | BindingFlags.Instance);
        var result = mainMethod!.Invoke(obj: executableInstance, [ dbConnection ]);

        Assert.True(interceptorRecorder.WasCalled, userMessage: "No interception code invoked");
        Assert.True(string.IsNullOrEmpty(interceptorRecorder.Diagnostics), userMessage: $"Expected no diagnostics from interceptorRecorder. Actual: {interceptorRecorder.Diagnostics}");
        
        return (TResult)result!;
    }
    
    private static SyntaxTree Parse(string filename, string text)
    {
        var stringText = SourceText.From(text, Encoding.UTF8);
        return SyntaxFactory.ParseSyntaxTree(stringText, InterceptorSupportedParseOptions, filename);
    }

    private static string ReadUserSourceCode<TExecutable>()
    {
        var userTypeName = typeof(TExecutable).Name;
        
        // it's very fragile to get user code cs files into output directory (btw we can't remove them from compilation, because we will use them for assertions)
        // so let's simply get back to test\ dir, and try to find Executables.UserCode from there
        var testDir = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetCurrentDirectory())!.FullName)!.FullName)!.FullName);

        var sourceCodeFile = Directory
            .GetFiles(
                path: Path.Combine(testDir!.FullName, "Dapper.AOT.Test.Integration.Executables", "UserCode"), 
                searchPattern: $"{userTypeName}.cs",
                searchOption: SearchOption.AllDirectories)
            .First();

        return File.ReadAllText(sourceCodeFile);
    }
}