using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class FileLengthAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 200;
    private const int GoodThreshold = 500;

    public string AnalyserName => "LoC";

    public AnalyserResult Analyse(string fileContent)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = 2
        };

        // if (string.IsNullOrEmpty(fileContent))
        // {
        //     return new AnalyserResult
        //     {
        //         AnalyserName = AnalyserName,
        //         Score = 0
        //     };
        // }
        //
        // var lineCount = CountLines(fileContent);
        // var score = CalculateScore(lineCount);
        //
        // return new AnalyserResult
        // {
        //     AnalyserName = AnalyserName,
        //     Score = score,
        // };
    }

    private static int CountLines(string filePath)
    {
        return File.ReadLines(filePath).Count(x => !x.StartsWith("//"));
    }

    private static int CalculateScore(int lineCount)
    {
        return lineCount switch
        {
            <= ExcellentThreshold => 2,
            <= GoodThreshold => 1,
            _ => 0
        };
    }
}