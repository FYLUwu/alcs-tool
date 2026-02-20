using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

public class App : IApp
{
    private readonly IFileAnalyserService _fileAnalyserService;
    private readonly IConsoleUi _consoleUi;
    private readonly IFilePathService _filePathService;

    public App(IFileAnalyserService fileAnalyserService, IConsoleUi consoleUi, IFilePathService filePathService)
    {
        _fileAnalyserService = fileAnalyserService;
        _consoleUi = consoleUi;
        _filePathService = filePathService;
    }

    public void Run(string[] args)
    {
        try
        {
            var allDirectoryFiles = Directory.GetFiles(args[0]);

            foreach (var filePath in allDirectoryFiles)
            {
                ProcessFile(filePath);
            }
        }
        catch (Exception exception)
        {
            _consoleUi.DisplayError(exception);
        }
    }

    private void ProcessFile(string filePath)
    {
        var fileName = _filePathService.GetFileName(filePath);
        var fileContent = _filePathService.GetFileContent(filePath);

        if (!fileName.EndsWith(".cs"))
        {
            return;
        }

        var report = _fileAnalyserService.Analyse(fileName, fileContent);
        _consoleUi.DisplayResults(report);
    }
}