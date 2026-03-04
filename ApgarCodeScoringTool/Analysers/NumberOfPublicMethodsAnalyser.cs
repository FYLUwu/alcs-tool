using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers;

public class NumberOfPublicMethodsAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 10;
    private const int AcceptableThreshold = 20;

    private readonly ISyntaxTreeService _syntaxTreeService;

    public string AnalyserName => "Number of public Methods";

    public NumberOfPublicMethodsAnalyser(ISyntaxTreeService syntaxTreeService)
    {
        _syntaxTreeService = syntaxTreeService;
    }

    public AnalyserResult Analyse(string fileContent)
    {
        var tree = _syntaxTreeService.GetSyntaxTree(fileContent);

        var root = tree.GetCompilationUnitRoot();

        var methods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .Where(m => m.Modifiers.Any(mod => mod.IsKind(SyntaxKind.PublicKeyword)))
            .ToList();

        var score = CalculateScore(methods.Count);
        return CreateResult(score);
    }

    private static ApgarScore CalculateScore(int nom)
    {
        return nom switch
        {
            <= ExcellentThreshold => ApgarScore.Ideal,
            <= AcceptableThreshold => ApgarScore.Acceptable,
            _ => ApgarScore.Poor
        };
    }

    private AnalyserResult CreateResult(ApgarScore score)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }
}