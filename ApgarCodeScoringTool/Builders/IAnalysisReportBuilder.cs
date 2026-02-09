using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public interface IAnalysisReportBuilder
{
    AnalysisReport Build(List<AnalyserResult> analysisResults, string fileName);
}