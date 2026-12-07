using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Options;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

namespace Dapper.CodeAnalysis;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(DapperCodeFixes)), Shared]

public sealed class DapperCodeFixes : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.CreateRange(new[]
    {
        DapperAnalyzer.Diagnostics.DapperAotNotEnabled.Id,
    });

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null) return; // any you want me to do what, exactly?

        foreach (var diagnostic in context.Diagnostics)
        {
            if (diagnostic is null) continue; // GIGO
            if (!DiagnosticsBase.TryGetFieldName(diagnostic.Id, out var fieldName)) continue; // unknown

            bool firstThisDiagnostic = true;
            SyntaxToken token = default;

            switch (fieldName)
            {
                case nameof(DapperAnalyzer.Diagnostics.DapperAotNotEnabled):
                    Register("Enable AOT", GlobalEnableAOT, nameof(GlobalEnableAOT));
                    break;
            }

            void Register(string label, Func<CodeFixContext, SyntaxToken, CancellationToken, Task<Document>> fix, string key)
            {
                if (firstThisDiagnostic)
                {
                    token = root!.FindToken(diagnostic!.Location.SourceSpan.Start);
                    firstThisDiagnostic = false;
                }
                context.RegisterCodeFix(CodeAction.Create(label, c => fix(context, token, c), key), diagnostic);
            }
        }
    }

    private static async Task<Document> GlobalEnableAOT(CodeFixContext context, SyntaxToken syntax, CancellationToken cancellation)
    {
        var document = context.Document;
        if (await document.GetSyntaxRootAsync(cancellation).ConfigureAwait(false) is not CompilationUnitSyntax root)
        {
            return document;
        }

        // the attribute must not mix line endings: take the file's own, not the workspace default
        var newLine = DetectNewLine(await document.GetTextAsync(cancellation).ConfigureAwait(false));

        // fully qualified, so no using directive is needed
        var attributeList = SyntaxFactory.AttributeList(
                SyntaxFactory.AttributeTargetSpecifier(SyntaxFactory.Token(SyntaxKind.ModuleKeyword)),
                SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Attribute(SyntaxFactory.ParseName("global::Dapper.DapperAot"))))
            .WithAdditionalAnnotations(Formatter.Annotation);

        // attribute lists print after extern aliases and usings, before everything else
        CompilationUnitSyntax newRoot;
        if (root.AttributeLists.Count != 0)
        {
            newRoot = root.InsertNodesBefore(root.AttributeLists[0], new[] { attributeList });
        }
        else if (root.Usings.Count != 0 || root.Externs.Count != 0)
        {
            // keep a blank line above the attribute, matching file layout conventions
            newRoot = root.AddAttributeLists(attributeList.WithLeadingTrivia(
                SyntaxFactory.EndOfLine(newLine ?? Environment.NewLine)));
        }
        else
        {
            // keep file-header trivia (license comments etc) above the attribute
            newRoot = root.WithLeadingTrivia()
                .AddAttributeLists(attributeList.WithLeadingTrivia(root.GetLeadingTrivia()));
        }

        OptionSet options = await document.GetOptionsAsync(cancellation).ConfigureAwait(false);
        if (newLine is not null)
        {
            options = options.WithChangedOption(FormattingOptions.NewLine, LanguageNames.CSharp, newLine);
        }

        return await Formatter.FormatAsync(document.WithSyntaxRoot(newRoot), Formatter.Annotation, options, cancellation)
            .ConfigureAwait(false);
    }

    private static string? DetectNewLine(SourceText text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n')
            {
                return i > 0 && text[i - 1] == '\r' ? "\r\n" : "\n";
            }
        }

        return null;
    }
}
