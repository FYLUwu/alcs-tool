using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

public class App(
    IFileAnalyserService fileAnalyserService,
    IConsoleUi consoleUi,
    IFilePathService filePathService,
    IDirectoryService directoryService)
    : IApp
{
    public void Run(string filePath, bool isQuiet)
    {
        try
        {
            ProcessFiles(filePath, isQuiet);
        }
        catch (Exception exception)
        {
            consoleUi.DisplayError(exception);
        }
    }

    private void ProcessFiles(string filePath, bool isQuiet)
    {
        var allDirectoryFiles = directoryService.GetAllFilesInDirectory(filePath)
            .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));

        foreach (var path in allDirectoryFiles)
        {
            ProcessFile(path, isQuiet);
        }
    }

    private void ProcessFile(string filePath, bool isQuiet)
    {
        var fileName = filePathService.GetFileName(filePath);
        var fileContent = filePathService.GetFileContent(filePath);

        var report = fileAnalyserService.Analyse(fileName, fileContent);
        consoleUi.DisplayResults(report, isQuiet);
    }
}