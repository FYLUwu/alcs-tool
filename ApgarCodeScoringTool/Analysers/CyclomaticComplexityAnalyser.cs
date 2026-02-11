using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class CyclomaticComplexityAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 7;
    private const int AcceptableThreshold = 15;

    public string AnalyserName => "Complexity";

    public AnalyserResult Analyse(string fileContent)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = 1
        };
    }
}