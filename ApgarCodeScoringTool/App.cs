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
        var fileName = _filePathService.GetFileName(args[0]);
        var fileContent = _filePathService.GetFileContent(args[0]);

        var result = _fileAnalyserService.Analyse(fileName, fileContent);

        _consoleUi.DisplayResults(result);
    }
}