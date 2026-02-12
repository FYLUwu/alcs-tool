using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.WriteLine($"Analysed file: {report.FileName}\n");

        var maxScore = 0;
        var totalScore = 0;
        foreach (var result in report.SingleResults)
        {
            Console.WriteLine($"{result.AnalyserName}: {(int)result.Score}");
            totalScore += (int)result.Score;
            maxScore += 2;
        }

        Console.WriteLine($"\nTotal score: {totalScore}/{maxScore}");
    }

    public void DisplayError(Exception exception)
    {
        Console.WriteLine(exception.Message);
    }
}