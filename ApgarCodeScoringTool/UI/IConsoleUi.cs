using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public interface IConsoleUi
{
    void DisplayResults(AnalysisReport report, bool isQuiet);
    void DisplayError(Exception exception);
}