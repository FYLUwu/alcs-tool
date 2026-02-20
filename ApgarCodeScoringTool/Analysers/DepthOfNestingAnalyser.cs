using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Analysers.Visitors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers;

public class DepthOfNestingAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 2;
    private const int AcceptableThreshold = 4;

    public string AnalyserName => "Depth of Nesting";

    public AnalyserResult Analyse(string fileContent)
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

        var root = tree.GetCompilationUnitRoot();
        var maxDepth = CalculateMaxNestingDepth(root);
        var score = CalculateScore(maxDepth);

        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }

    private static bool HasErrors(SyntaxTree tree)
    {
        return tree.GetDiagnostics()
            .Any(d => d.Severity == DiagnosticSeverity.Error);
    }

    private static int CalculateMaxNestingDepth(CompilationUnitSyntax root)
    {
        var methods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .ToList();

        if (methods.Count == 0)
        {
            return 0;
        }

        var maxDepth = 0;
        var visitor = new NestingDepthVisitor();

        foreach (var method in methods)
        {
            visitor.Visit(method.Body ?? (SyntaxNode)method.ExpressionBody ?? method);

            if (visitor.MaxDepth > maxDepth)
            {
                maxDepth = visitor.MaxDepth;
            }
        }

        return maxDepth;
    }

    private static ApgarScore CalculateScore(int depth) => depth switch
    {
        <= ExcellentThreshold => ApgarScore.Ideal,
        <= AcceptableThreshold => ApgarScore.Acceptable,
        _ => ApgarScore.Poor
    };
}
