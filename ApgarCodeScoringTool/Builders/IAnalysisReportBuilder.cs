using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public interface IAnalysisReportBuilder
{
    AnalysisReport Build(List<AnalysisResult> analysisResults, string fileName);
}