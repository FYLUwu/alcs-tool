using ApgarCodeScoringTool.Models;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(AnalysisReport report)
    {
        // var logo = new CanvasImage(@"C:\Users\JannickThomsen\Desktop\Projekte\Azubi_Projekte\ApgarCodeScoringTool\ApgarCodeScoringTool\resources\amagno_logo_RGB_lettering_leuchtrot.png")
        //     .MaxWidth(14)
        //     .NearestNeighborResampler()
        //     .PixelWidth(2);

        AnsiConsole.Write(new Rule());

        var titlePanel = new Panel($"{report.FileName}")
            .Header("[yellow]Analysed file[/]")
            .BorderColor(Color.Gray42);

        var table = new Table()
            .AddColumn("Analyser").LeftAligned()
            .AddColumn("Result").LeftAligned()
            .BorderColor(Color.Gray42);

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

        var totalScorePanel = new Panel($"Total score: {report.FullScore}/{report.MaxScore}")
            .Header("[yellow]Total score[/]")
            .BorderColor(Color.Gray42);

        var resultPanel = new Panel(new Columns(new Rows(titlePanel, table), new Rows(totalScorePanel)/*, new Columns(logo)*/))
            .Header("Results")
            .Expand()
            .Collapse();

        AnsiConsole.Write(Align.Center(resultPanel));
    }

    // public void DisplayResults(AnalysisReport report)
    // {
    //     Console.ForegroundColor = ConsoleColor.Green;
    //     Console.WriteLine($"Analysed file: {report.FileName}\n");
    //     Console.ResetColor();
    //
    //     foreach (var result in report.SingleResults)
    //     {
    //         var score = (int)result.Score;
    //         Console.WriteLine($"{result.AnalyserName}: {score}");
    //     }
    //
    //     Console.WriteLine("--------------------------------------------------------");
    //     Console.WriteLine($"Total score: {report.FullScore}/{report.MaxScore}");
    //     Console.WriteLine("--------------------------------------------------------");
    // }

    public void DisplayError(Exception exception)
    {
        AnsiConsole.WriteException(exception, ExceptionFormats.ShortenEverything);
    }
}