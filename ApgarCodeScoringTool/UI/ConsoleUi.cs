using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using Spectre.Console;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    // public void DisplayResults(AnalysisReport report)
    // {
    //     AnsiConsole.Write(new Rule());
    //
    //     var titlePanel = CreateTitlePanel(report);
    //     var totalScorePanel = CreateTotalScorePanel(report);
    //     var resultTable = CreateResultTable();
    //
    //     EnrichResultTable(report, resultTable);
    //
    //     var resultPanel = CreateResultPanel(titlePanel, resultTable, totalScorePanel);
    //     AnsiConsole.Write(Align.Center(resultPanel));
    // }

    /// <summary>
    /// Alternative Method for DisplayResults with simpler formatting.
    /// </summary>
    public void DisplayResults(AnalysisReport report)
    {
        Console.ForegroundColor = GetCaptionColor(report);
        Console.WriteLine($"{report.FileName} : {report.FullScore}/{report.MaxScore}");
        Console.ResetColor();

        foreach (var result in report.SingleResults)
        {
            var score = (int)result.Score;
            Console.Write($"- {result.AnalyserName}: ");
            Console.ForegroundColor  = GetForegroundColor(result.Score);
            Console.WriteLine($"{score}");
            Console.ResetColor();
        }

        Console.WriteLine();
        //
        // Console.WriteLine("--------------------------------------------------------");
        // Console.WriteLine($"Total score: {report.FullScore}/{report.MaxScore}");
        // Console.WriteLine("--------------------------------------------------------");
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

    private static void EnrichResultTable(AnalysisReport report, Table table)
    {
        foreach (var result in report.SingleResults)
        {
            var score = (int)result.Score;
            var color = score switch
            {
                >= 2 => "green",
                >= 1 => "yellow",
                _ => "red"
            };

            table.AddRow(result.AnalyserName, $"[{color}]{score}[/]");
        }
    }

    private static Panel CreateResultPanel(Panel titlePanel, Table table, Panel totalScorePanel)
    {
        var resultPanel = new Panel(new Columns(new Rows(titlePanel, table), new Rows(totalScorePanel)))
            .Header("Results")
            .Expand()
            .Collapse();
        return resultPanel;
    }

    private static Panel CreateTotalScorePanel(AnalysisReport report)
    {
        var totalScorePanel = new Panel($"Total score: {report.FullScore}/{report.MaxScore}")
            .Header("[yellow]Total score[/]")
            .BorderColor(Color.Gray42);
        return totalScorePanel;
    }

    private static Table CreateResultTable()
    {
        var table = new Table()
            .AddColumn("Analyser").LeftAligned()
            .AddColumn("Result").LeftAligned()
            .BorderColor(Color.Gray42);
        return table;
    }

    private static Panel CreateTitlePanel(AnalysisReport report)
    {
        var titlePanel = new Panel($"{report.FileName}")
            .Header("[yellow]Analysed file[/]")
            .BorderColor(Color.Gray42);
        return titlePanel;
    }


    public void DisplayError(Exception exception)
    {
        AnsiConsole.WriteException(exception, ExceptionFormats.ShortenEverything);
    }
}