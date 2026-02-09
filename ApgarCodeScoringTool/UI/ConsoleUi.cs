using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        Console.WriteLine($"Analysed file: {report.AnalysedFileName}\n");

        foreach (var result in report.SingleResults)
        {
            Console.WriteLine($"{result.Key}: {result.Value}\n");
        }

        Console.WriteLine($"Total score: {report.TotalScore}/{report.MaxScore}");
    }
}