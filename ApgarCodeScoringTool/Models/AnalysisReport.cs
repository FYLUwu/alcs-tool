using ApgarCodeScoringTool.Enums;

namespace ApgarCodeScoringTool.Models;

public class AnalysisReport
{
    public required string FileName { get; init; }
    public required List<AnalyserResult> SingleResults { get; init; }
    public int FullScore
    {
        get { return SingleResults?.Sum(e => (int)e.Score) ?? 0; }
    }

    public int MaxScore
    {
        get { return SingleResults?.Count * (int)ApgarScore.Ideal ?? 0; }
    }
}