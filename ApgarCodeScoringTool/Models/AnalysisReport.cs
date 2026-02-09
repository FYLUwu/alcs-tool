namespace ApgarCodeScoringTool.Models;

public class AnalysisReport
{
    public required string FileName { get; init; }
    public required Dictionary<string, int> SingleResults { get; init; } //todo: use singleanalyserresult list
    public int TotalScore { get; init; }
    public int MaxScore { get; init; }
}