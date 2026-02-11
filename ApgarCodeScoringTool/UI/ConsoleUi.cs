using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.WriteLine($"Analysed file: {report.FileName}\n");

        foreach (var result in report.SingleResults)
        {
            Console.WriteLine($"{result.AnalyserName}: {result.Score}");
        }

        Console.WriteLine($"\nTotal score: {report.TotalScore}/{report.MaxScore}");
    }

    public void DisplayError(Exception exception)
    {
        Console.WriteLine(exception.Message);
    }
}