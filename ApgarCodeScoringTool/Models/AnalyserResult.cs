using ApgarCodeScoringTool.Enums;

namespace ApgarCodeScoringTool.Models;

public class AnalyserResult
{
    public required string AnalyserName { get; init; }
    public ApgarScore Score { get; init; }
}