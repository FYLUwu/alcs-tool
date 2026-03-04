namespace ApgarCodeScoringTool.Services;

public interface IDirectoryService
{
    public string[] GetAllFilesInDirectory(string[] args);
    string[] GetAllFilesInDirectory(string pathPattern);
}