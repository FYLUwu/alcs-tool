using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public interface IAnalysisReportBuilder
{
    AnalysisReport Build(List<SingleAnalyserResult> analysisResults, string fileName);
}