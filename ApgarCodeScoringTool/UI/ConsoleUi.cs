using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using Spectre.Console;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report, bool isQuiet)
    {
        Console.ForegroundColor = GetCaptionColor(report);
        Console.WriteLine($"{report.FileName} : {report.FullScore}/{report.MaxScore}");
        Console.ResetColor();

        if (!isQuiet)
        {
            foreach (var result in report.SingleResults)
            {
                var score = (int)result.Score;
                Console.Write($"- {result.AnalyserName}: ");
                Console.ForegroundColor  = GetForegroundColor(result.Score);
                Console.WriteLine($"{score}");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
    }

    private static ConsoleColor GetForegroundColor(ApgarScore score)
    {
        if (score >= ApgarScore.Ideal)
        {
            return ConsoleColor.Green;
        }

        if (score >= ApgarScore.Acceptable)
        {
            return ConsoleColor.Yellow;
        }

        return ConsoleColor.Red;
    }

    private static ConsoleColor GetCaptionColor(AnalysisReport report)
    {
        if (report.FullScore >= 8)
        {
            return ConsoleColor.Green;
        }

        if (report.FullScore >= 5)
        {
            return ConsoleColor.Yellow;
        }

        return ConsoleColor.Red;
    }

    public void DisplayError(Exception exception)
    {
        AnsiConsole.WriteException(exception, ExceptionFormats.ShortenEverything);
    }
}