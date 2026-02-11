using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Builders;

public interface IAnalysisReportBuilder
{
    AnalysisReport Build(IEnumerable<AnalyserResult> analysisResults, string fileName);
}