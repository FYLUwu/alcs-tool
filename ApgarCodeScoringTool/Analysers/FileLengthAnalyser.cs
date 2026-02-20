using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ApgarCodeScoringTool.Analysers;

public class FileLengthAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 200;
    private const int AcceptableThreshold = 500;

    private readonly ISyntaxTreeService _syntaxTreeService;

    public string AnalyserName => "File Length";

    public FileLengthAnalyser(ISyntaxTreeService syntaxTreeService)
    {
        _syntaxTreeService = syntaxTreeService;
    }

    public AnalyserResult Analyse(string fileContent)
    {
        var tree = _syntaxTreeService.GetSyntaxTree(fileContent);

        var codeLines = GetCodeLineCount(tree);

        var score = CalculateScore(codeLines);
        return CreateResult(score);
    }

    private static int GetCodeLineCount(SyntaxTree tree)
    {
        var root = tree.GetCompilationUnitRoot();

        var codeLines = root.DescendantNodes()
            .Select(node => tree.GetLineSpan(node.Span).StartLinePosition.Line)
            .Distinct()
            .Count();
        return codeLines;
    }

    private static ApgarScore CalculateScore(int loc)
    {
        return loc switch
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