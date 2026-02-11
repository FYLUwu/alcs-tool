using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class CohesionAnalyser : ICodeAnalyser
{
    private const double ExcellentThreshold = 0.33;
    private const double AcceptableThreshold = 0.66;

    public string AnalyserName => "Cohesion";

    public AnalyserResult Analyse(string fileContent)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = 0
        };
    }
}