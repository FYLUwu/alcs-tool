using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public class AnalysisReportBuilder : IAnalysisReportBuilder
{
    public string Build(List<AnalysisResult> analysisResults)
    {
        return analysisResults.First().Score.ToString();
    }
}