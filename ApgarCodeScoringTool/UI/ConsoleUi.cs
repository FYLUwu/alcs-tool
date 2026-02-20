using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Analysed file: {report.FileName}\n");
        Console.ResetColor();

        foreach (var result in report.SingleResults)
        {
            var score = (int)result.Score;
            Console.WriteLine($"{result.AnalyserName}: {score}");
        }

        Console.WriteLine("--------------------------------------------------------");
        Console.WriteLine($"Total score: {report.FullScore}/{report.MaxScore}");
        Console.WriteLine("--------------------------------------------------------");
    }

    public void DisplayError(Exception exception)
    {
        Console.WriteLine(exception.Message);
    }
}