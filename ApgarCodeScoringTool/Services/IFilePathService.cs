namespace ApgarCodeScoringTool.Services;

public interface IFilePathService
{
    string GetFileName(string[] filePath);
    string GetFileContent(string[] filePath);
}