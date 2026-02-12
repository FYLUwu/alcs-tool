using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class CyclomaticComplexityAnalyser : ICodeAnalyser
{
    public string AnalyserName => "Complexity";

    public AnalyserResult Analyse(string fileContent)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = ApgarScore.Acceptable
        };
    }
}