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
            var file = args[0];

            var fileName = _filePathService.GetFileName(file);
            var fileContent = _filePathService.GetFileContent(file);

            var report = _fileAnalyserService.Analyse(fileName, fileContent);
            _consoleUi.DisplayResults(report);
        }
        catch (Exception exception)
        {
            _consoleUi.DisplayError(exception);
        }
    }
}