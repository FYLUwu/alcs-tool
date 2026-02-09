using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.WriteLine($"Analysed file: {report.AnalysedFileName}\n");

        foreach (var result in report.SingleResults)
        {
            Console.WriteLine($"{result.Key}: {result.Value}");
        }

        Console.WriteLine($"\nTotal score: {report.TotalScore}/{report.MaxScore}");
    }
}