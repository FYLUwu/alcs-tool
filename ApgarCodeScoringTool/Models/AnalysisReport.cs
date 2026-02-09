namespace ApgarCodeScoringTool.Models;

public class AnalysisReport
{
    public required string AnalysedFileName { get; init; }
    public required Dictionary<string, int> SingleResults { get; init; }
    public int TotalScore { get; init; }
    public int MaxScore { get; init; }
}