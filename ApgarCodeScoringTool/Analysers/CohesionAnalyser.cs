using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class CohesionAnalyser : ICodeAnalyser
{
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