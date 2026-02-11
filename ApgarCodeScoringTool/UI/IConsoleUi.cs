using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public interface IConsoleUi
{
    void DisplayResults(AnalysisReport report);
    void DisplayError(Exception exception);
}