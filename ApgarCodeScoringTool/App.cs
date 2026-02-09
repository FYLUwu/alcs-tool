using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

// Program entry point
public class App : IApp
{
    private readonly string[] _args;
    private readonly IFileAnalyserService _fileAnalyserService;
    private readonly IConsoleUi _consoleUi;

    // ReSharper disable once ConvertToPrimaryConstructor
    public App(string[] args, IFileAnalyserService fileAnalyserService, IConsoleUi consoleUi)
    {
        _args = args;
        _fileAnalyserService = fileAnalyserService;
        _consoleUi = consoleUi;
    }

    public void Run()
    {
        var result = _fileAnalyserService.Analyse(_args);
        _consoleUi.DisplayResults(result);
    }
}