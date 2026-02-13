using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers;

public class CyclomaticComplexityAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 5;
    private const int AcceptableThreshold = 10;

    public string AnalyserName => "Cyclomatic Complexity";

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

        var complexity = CalculateComplexity(tree);
        var score = CalculateScore(complexity);

        return CreateResult(score);
    }

    private static bool HasErrors(SyntaxTree tree)
    {
        var diagnostics = tree.GetDiagnostics();
        var isContentInvalid = diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
        return isContentInvalid;
    }

    private static int CalculateComplexity(SyntaxTree tree)
    {
        var root = tree.GetCompilationUnitRoot();

        var methods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .ToList();

        if (methods.Count == 0)
        {
            return 1 + root.DescendantNodes().Count(IsDecisionPoint);
        }

        var complexities = methods
            .Select(CalculateMethodComplexity)
            .ToList();

        var maxValue = complexities.Max();
        return maxValue;
    }

    private static int CalculateMethodComplexity(MethodDeclarationSyntax method)
    {
        var complexity = 1;
        complexity += method.DescendantNodes()
            .Count(IsDecisionPoint);
        return complexity;
    }


    private static bool IsDecisionPoint(SyntaxNode node)
    {
        return node.Kind() switch
        {
            SyntaxKind.IfStatement => true,
            SyntaxKind.ElseClause => true,
            SyntaxKind.ConditionalExpression => true,
            SyntaxKind.CoalesceExpression => true,
            SyntaxKind.ForStatement => true,
            SyntaxKind.ForEachStatement => true,
            SyntaxKind.WhileStatement => true,
            SyntaxKind.DoStatement => true,
            SyntaxKind.SwitchSection => true,
            SyntaxKind.CaseSwitchLabel => true,
            SyntaxKind.CatchClause => true,
            SyntaxKind.LogicalAndExpression => true,
            SyntaxKind.LogicalOrExpression => true,
            _ => false
        };
    }

    private static ApgarScore CalculateScore(int complexity) => complexity switch
    {
        <= ExcellentThreshold => ApgarScore.Ideal,
        <= AcceptableThreshold => ApgarScore.Acceptable,
        _ => ApgarScore.Poor
    };

    private AnalyserResult CreateResult(ApgarScore score)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }
}
