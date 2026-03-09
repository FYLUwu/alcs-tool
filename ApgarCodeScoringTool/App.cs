using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

public class App : IApp
{
    private readonly IConsoleUi _consoleUi;
    private readonly IDirectoryService _directoryService;
    private readonly IFileAnalyserService _fileAnalyserService;
    private readonly IFilePathService _filePathService;

    public App(IFileAnalyserService fileAnalyserService, IConsoleUi consoleUi, IFilePathService filePathService,
        IDirectoryService directoryService)
    {
        _fileAnalyserService = fileAnalyserService;
        _consoleUi = consoleUi;
        _filePathService = filePathService;
        _directoryService = directoryService;
    }

    public void Run(string filePath, bool isQuiet)
    {
        try
        {
            ProcessFiles(filePath, isQuiet);
        }
        catch (Exception exception)
        {
            _consoleUi.DisplayError(exception);
        }
    }

    private void ProcessFiles(string filePath, bool isQuiet)
    {
        var allDirectoryFiles = _directoryService.GetAllFilesInDirectory(filePath);

        foreach (var path in allDirectoryFiles)
        {
            ProcessFile(path, isQuiet);
        }
    }

    private void ProcessFile(string filePath, bool isQuiet)
    {
        var fileName = _filePathService.GetFileName(filePath);
        var fileContent = _filePathService.GetFileContent(filePath);

        var report = _fileAnalyserService.Analyse(fileName, fileContent);
        _consoleUi.DisplayResults(report, isQuiet);
    }
}