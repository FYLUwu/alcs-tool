using ApgarCodeScoringTool.Enums;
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
            throw new ArgumentNullException(nameof(fileContent));
        }

        var codeLines = GetCodeLineCount(fileContent);  // ToDo: can throw

        var score = CalculateScore(codeLines);
        return CreateResult(score);
    }

    private static int GetCodeLineCount(string fileContent)
    {
        var tree = CSharpSyntaxTree.ParseText(fileContent);
        var root = tree.GetCompilationUnitRoot();

        var diagnostics = tree.GetDiagnostics();

        var contentIsInvalid = diagnostics.Any(x => x.WarningLevel == 0);
        if (contentIsInvalid)
        {
            throw new InvalidOperationException();
        }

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