namespace ApgarCodeScoringTool.Services;

public class DirectoryService : IDirectoryService
{
    public string[] GetAllFilesInDirectory(string[] args)
    {
        return Directory.GetFiles(args[0], "*.cs", SearchOption.AllDirectories);
    }
}