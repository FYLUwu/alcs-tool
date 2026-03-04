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

    public void Run(string[] args)
    {
        try
        {
            var mainArgument = args[0];

            ProcessFiles(mainArgument);
        }
        catch (Exception exception)
        {
            _consoleUi.DisplayError(exception);
        }
    }

    private void ProcessFiles(string pathPattern)
    {
        var allDirectoryFiles = _directoryService.GetAllFilesInDirectory(pathPattern);

        foreach (var filePath in allDirectoryFiles)
        {
            ProcessFile(filePath);
        }
    }

    private void ProcessFile(string filePath)
    {
        var fileName = _filePathService.GetFileName(filePath);
        var fileContent = _filePathService.GetFileContent(filePath);

        var report = _fileAnalyserService.Analyse(fileName, fileContent);
        _consoleUi.DisplayResults(report);
    }
}