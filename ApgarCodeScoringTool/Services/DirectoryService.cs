namespace ApgarCodeScoringTool.Services;

public class DirectoryService : IDirectoryService
{
    public string[] GetAllFilesInDirectory(string[] args)
    {
        return Directory.GetFiles(args[0], "*.cs", SearchOption.AllDirectories);
    }

    public string[] GetAllFilesInDirectory(string pathPattern)
    {
        var path = Path.GetDirectoryName(pathPattern);
        var pattern = Path.GetFileName(pathPattern);

        if (path == null)
        {
            return [];
        }

        return Directory.GetFiles(path, pattern, SearchOption.AllDirectories);
    }
}