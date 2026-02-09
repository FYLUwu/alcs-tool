using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

public class App : IApp
{
    private readonly string[] _args;
    private readonly IFileAnalyserService _fileAnalyserService;
    private readonly IConsoleUi _consoleUi;

    public App(string[] args, IFileAnalyserService fileAnalyserService, IConsoleUi consoleUi)
    {
        _args = args;
        _fileAnalyserService = fileAnalyserService;
        _consoleUi = consoleUi;
    }

    public void Run()  // todo add args[] as param
    {
        var result = _fileAnalyserService.Analyse(_args);// todo use var filename as param in analyse
        _consoleUi.DisplayResults(result);
    }
}