namespace ApgarCodeScoringTool.Services;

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