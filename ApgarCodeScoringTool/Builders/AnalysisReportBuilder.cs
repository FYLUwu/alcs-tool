using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public class AnalysisReportBuilder : IAnalysisReportBuilder
{
    public AnalysisReport Build(List<AnalyserResult> analysisResults, string fileName)
    {
        return new AnalysisReport
        {
            FileName = fileName,
            SingleResults = analysisResults,
            TotalScore = analysisResults.Sum(r => r.Score),
            MaxScore =  analysisResults.Count * 2
        };
    }
}