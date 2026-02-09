using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public class AnalysisReportBuilder : IAnalysisReportBuilder
{
    public AnalysisReport Build(List<SingleAnalyserResult> analysisResults, string fileName)
    {
        var analyserResults = new Dictionary<string, int>();
        foreach (var result in analysisResults)
        {
            analyserResults.Add(result.AnalyserName, result.Score);
        }

        return new AnalysisReport
        {
            AnalysedFileName = fileName,
            SingleResults = analyserResults,
            TotalScore = analysisResults.Sum(r => r.Score),
            MaxScore =  analysisResults.Count * 2
        };
    }
}