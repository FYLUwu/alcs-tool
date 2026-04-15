using ApgarCodeScoringTool.Models;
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
    public void Run(AppOptions options)
    {
        try
        {
            ProcessFiles(options);
        }
        catch (Exception exception)
        {
            consoleUi.DisplayError(exception);
        }
    }

    private void ProcessFiles(AppOptions options)
    {
        var allDirectoryFiles = directoryService.GetAllFilesInDirectory(options.filePath)
            .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));

        foreach (var path in allDirectoryFiles)
        {
            ProcessFile(options);
        }
    }

    private void ProcessFile(AppOptions options)
    {
        var fileName = filePathService.GetFileName(options.filePath);
        var fileContent = filePathService.GetFileContent(options.filePath);

        var report = fileAnalyserService.Analyse(fileName, fileContent);
        consoleUi.DisplayResults(report, options.isQuiet);
    }
}