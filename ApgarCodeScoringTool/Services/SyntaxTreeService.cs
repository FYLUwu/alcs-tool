using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ApgarCodeScoringTool.Services;

public class SyntaxTreeService
    : ISyntaxTreeService
{
    public SyntaxTree GetSyntaxTree(string fileContent)
    {
        if (string.IsNullOrWhiteSpace(fileContent))
        {
            throw new ArgumentNullException(nameof(fileContent));
        }

        var tree = CSharpSyntaxTree.ParseText(fileContent);

        if (HasErrors(tree))
        {
            throw new InvalidDataException(nameof(tree));
        }

        return tree;
    }

    private bool HasErrors(SyntaxTree tree)
    {
        var diagnostics = tree.GetDiagnostics();
        var isContentInvalid = diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
        return isContentInvalid;
    }
}