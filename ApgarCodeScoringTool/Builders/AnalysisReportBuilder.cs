using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public class AnalysisReportBuilder : IAnalysisReportBuilder
{
    public AnalysisReport Build(IEnumerable<AnalyserResult> analysisResults, string fileName)
    {
        var results = analysisResults.ToList();

        return new AnalysisReport
        {
            FileName = fileName,
            SingleResults = results,
            TotalScore = results.Sum(r => r.Score),
            MaxScore =  results.Count * 2
        };
    }
}