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
            var mainArgument = args[0];

            if (IsSingleFile(mainArgument))
            {
                ProcessFile(mainArgument);
            }
            else
            {
                ProcessDirectory(args);
            }
        }
        catch (Exception exception)
        {
            _consoleUi.DisplayError(exception);
        }
    }

    private void ProcessDirectory(string[] args)
    {
        var allDirectoryFiles = Directory.GetFiles(args[0], "*.cs", SearchOption.AllDirectories);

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

    private static bool IsSingleFile(string argument)
    {
        return argument.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);
    }
}