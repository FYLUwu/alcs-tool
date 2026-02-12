namespace ApgarCodeScoringTool.Models;

public class AnalysisReport
{
    public required string FileName { get; init; }
    public required List<AnalyserResult> SingleResults { get; init; }
}