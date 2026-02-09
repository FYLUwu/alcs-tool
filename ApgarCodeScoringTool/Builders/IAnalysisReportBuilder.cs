using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public interface IAnalysisReportBuilder
{
    string Build(List<AnalysisResult> analysisResults);
}