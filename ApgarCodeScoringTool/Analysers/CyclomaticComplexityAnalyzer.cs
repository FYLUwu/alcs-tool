// Analyzers/CyclomaticComplexityAnalyzer.cs

using System.Text;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;

namespace ApgarCodeScoringTool.Analysers;

public class CyclomaticComplexityAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 7;
    private const int AcceptableThreshold = 15;

    public string AnalyserName => "Complexity";

    private readonly IFilePathService _filePathService;

    public CyclomaticComplexityAnalyser(IFilePathService filePathService)
    {
        _filePathService  = filePathService;
    }

    public SingleAnalyserResult Analyse(string filePath)
    {
        var fileContent = _filePathService.GetFileContent(filePath);

        if (string.IsNullOrEmpty(fileContent))
        {
            return new SingleAnalyserResult
            {
                AnalyserName = AnalyserName,
                Score = 0
            };
        }

        var complexity = CalculateCyclomaticComplexity(fileContent);
        var score = CalculateScore(complexity);

        return new SingleAnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }

    private static int CalculateCyclomaticComplexity(string fileContent)
    {
        var complexity = 1;

        var cleanedContent = RemoveStringsAndComments(fileContent);

        complexity += CountOccurrences(cleanedContent, "if");
        complexity += CountOccurrences(cleanedContent, "else if");
        complexity += CountOccurrences(cleanedContent, "for");
        complexity += CountOccurrences(cleanedContent, "foreach");
        complexity += CountOccurrences(cleanedContent, "while");
        complexity += CountOccurrences(cleanedContent, "do");
        complexity += CountOccurrences(cleanedContent, "case");
        complexity += CountOccurrences(cleanedContent, "catch");
        complexity += CountOccurrences(cleanedContent, "&&");
        complexity += CountOccurrences(cleanedContent, "||");
        complexity += CountOccurrences(cleanedContent, "??");
        complexity += CountOccurrences(cleanedContent, "?");
        complexity += CountOccurrences(cleanedContent, ".Where(");

        return complexity;
    }

    private static string RemoveStringsAndComments(string content) //ToDo: zu gross
    {
        var result = new StringBuilder();
        var inString = false;
        var inSingleLineComment = false;
        var inMultiLineComment = false;
        var previousChar = '\0';

        for (var i = 0; i < content.Length; i++)
        {
            var currentChar = content[i];
            var nextChar = i + 1 < content.Length ? content[i + 1] : '\0';

            if (!inString && currentChar == '/' && nextChar == '*')
            {
                inMultiLineComment = true;
                i++;
                continue;
            }

            if (inMultiLineComment && currentChar == '*' && nextChar == '/')
            {
                inMultiLineComment = false;
                i++;
                continue;
            }

            if (!inString && currentChar == '/' && nextChar == '/')
            {
                inSingleLineComment = true;
                continue;
            }

            if (inSingleLineComment && currentChar == '\n')
            {
                inSingleLineComment = false;
                result.Append(currentChar);
                continue;
            }

            if (currentChar == '"' && previousChar != '\\')
            {
                inString = !inString;
                previousChar = currentChar;
                continue;
            }

            if (!inString && !inSingleLineComment && !inMultiLineComment)
            {
                result.Append(currentChar);
            }

            previousChar = currentChar;
        }

        return result.ToString();
    }

    private static int CountOccurrences(string content, string keyword)
    {
        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(keyword))
            return 0;

        var count = 0;
        var position = 0;

        while ((position = content.IndexOf(keyword, position, StringComparison.Ordinal)) != -1)
        {
            var isWordStart = position == 0 ||
                              !char.IsLetterOrDigit(content[position - 1]);
            var isWordEnd = position + keyword.Length >= content.Length ||
                            !char.IsLetterOrDigit(content[position + keyword.Length]);

            if (isWordStart && isWordEnd)
            {
                count++;
            }

            position += keyword.Length;
        }

        return count;
    }

    private static int CalculateScore(int complexity)
    {
        return complexity switch
        {
            <= ExcellentThreshold => 2,
            <= AcceptableThreshold => 1,
            _ => 0
        };
    }
}