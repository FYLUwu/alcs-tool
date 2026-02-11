namespace ApgarCodeScoringTool.Models;

public class AnalysisReport
{
    public required string FileName { get; init; }
    public required List<AnalyserResult> SingleResults { get; init; }
    public int TotalScore { get; init; } // ToDo:
    public int MaxScore { get; init; } // ToDo:
}