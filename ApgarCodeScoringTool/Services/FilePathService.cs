using System.Diagnostics.CodeAnalysis;

namespace ApgarCodeScoringTool.Services;

[ExcludeFromCodeCoverage]
public class FilePathService : IFilePathService
{
    public string GetFileName(string filePath)
    {
        return Path.GetFileName(filePath);
    }

    public string GetFileContent(string filePath)
    {
        return File.ReadAllText(filePath);
    }
}