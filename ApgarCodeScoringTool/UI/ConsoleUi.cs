using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.WriteLine($"Analysed file: {report.FileName}\n");

        foreach (var result in report.SingleResults)
        {
            var score = (int)result.Score;
            Console.WriteLine($"{result.AnalyserName}: {score}");
        }

        Console.WriteLine($"\nTotal score: {report.FullScore}/{report.MaxScore}");
    }

    public void DisplayError(Exception exception)
    {
        Console.WriteLine(exception.Message);
    }
}