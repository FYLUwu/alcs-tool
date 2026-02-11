using ApgarCodeScoringTool.Models;
using Microsoft.CodeAnalysis.CSharp;

namespace ApgarCodeScoringTool.Analysers;

public class FileLengthAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 200;
    private const int AcceptableThreshold = 500;

    public string AnalyserName => "LoC";

    public AnalyserResult Analyse(string fileContent)
    {
        if (string.IsNullOrWhiteSpace(fileContent))
        {
            return CreateResult(2);
        }

        var tree = CSharpSyntaxTree.ParseText(fileContent);
        var root = tree.GetCompilationUnitRoot();

        var codeLines = root.DescendantNodes()
            .Select(node => tree.GetLineSpan(node.Span).StartLinePosition.Line)
            .Distinct()
            .Count();

        var score = CalculateScore(codeLines);
        return CreateResult(score);
    }

    private static int CalculateScore(int loc) => loc switch
    {
        <= ExcellentThreshold => 2,
        <= AcceptableThreshold => 1,
        _ => 0
    };

    private AnalyserResult CreateResult(int score)
    {
        return new AnalyserResult()
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }
}