using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public interface IConsoleUi
{
    public void DisplayResults(AnalysisReport report);
}