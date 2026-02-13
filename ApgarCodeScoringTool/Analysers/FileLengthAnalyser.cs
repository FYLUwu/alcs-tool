using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ApgarCodeScoringTool.Analysers;

public class FileLengthAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 200;
    private const int AcceptableThreshold = 500;

    public string AnalyserName => "LoC";

    public AnalyserResult Analyse(string fileContent)  // ToDO: macht zu viel, parsing, error handling etc. vllt in service??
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

        var codeLines = GetCodeLineCount(tree);

        var score = CalculateScore(codeLines);
        return CreateResult(score);
    }

    private static bool HasErrors(SyntaxTree tree)
    {
        var diagnostics = tree.GetDiagnostics();
        var isContentInvalid = diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
        return isContentInvalid;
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