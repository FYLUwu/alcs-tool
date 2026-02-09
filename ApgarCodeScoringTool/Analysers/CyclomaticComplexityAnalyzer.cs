// Analyzers/CyclomaticComplexityAnalyzer.cs

using System.Text;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;

namespace ApgarCodeScoringTool.Analysers;

public class CyclomaticComplexityAnalyser : ICodeAnalyser
{
    // Best practice thresholds based on McCabe and industry standards
    private const int ExcellentThreshold = 7;   // Low risk, simple
    private const int AcceptableThreshold = 15; // Moderate risk
    // Above 15 = High risk, needs refactoring

    public string AnalyserName => "Cyclomatic Complexity";

    private readonly IFilePathService _filePathService;

    public CyclomaticComplexityAnalyser(IFilePathService filePathService)
    {
        _filePathService  = filePathService;
    }

    public AnalysisResult Analyse(string filePath)
    {
        var fileContent = _filePathService.GetFileContent(filePath);

        if (string.IsNullOrEmpty(fileContent))
        {
            return new AnalysisResult
            {
                AnalyserName = AnalyserName,
                Score = 0
            };
        }

        var complexity = CalculateCyclomaticComplexity(fileContent);
        var score = CalculateScore(complexity);

        return new AnalysisResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }

    private int CalculateCyclomaticComplexity(string fileContent)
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

    private static string RemoveStringsAndComments(string content)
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

            // Handle multi-line comments
            if (!inString && currentChar == '/' && nextChar == '*')
            {
                inMultiLineComment = true;
                i++; // Skip the '*'
                continue;
            }

            if (inMultiLineComment && currentChar == '*' && nextChar == '/')
            {
                inMultiLineComment = false;
                i++; // Skip the '/'
                continue;
            }

            // Handle single-line comments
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

            // Handle strings
            if (currentChar == '"' && previousChar != '\\')
            {
                inString = !inString;
                previousChar = currentChar;
                continue;
            }

            // Only add characters that are not in comments or strings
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

        int count = 0;
        int position = 0;

        // Use word boundary checking to avoid false positives
        // e.g., "differentiate" shouldn't match "if"
        while ((position = content.IndexOf(keyword, position, StringComparison.Ordinal)) != -1)
        {
            // Check if it's a standalone keyword (not part of another word)
            bool isWordStart = position == 0 ||
                               !char.IsLetterOrDigit(content[position - 1]);
            bool isWordEnd = position + keyword.Length >= content.Length ||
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
            // Best practices: ≤7 excellent, ≤15 acceptable, >15 needs refactoring
            <= ExcellentThreshold => 2,
            <= AcceptableThreshold => 1,
            _ => 0
        };
    }
}