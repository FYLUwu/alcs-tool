using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;

namespace ApgarCodeScoringTool;

public class App : IApp
{
    private readonly IFileAnalyserService _fileAnalyserService;
    private readonly IConsoleUi _consoleUi;
    private readonly IFilePathService _filePathService;
    private readonly IDirectoryService _directoryService;

    public App(IFileAnalyserService fileAnalyserService, IConsoleUi consoleUi, IFilePathService filePathService, IDirectoryService directoryService)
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
        var allDirectoryFiles = _directoryService.GetAllFilesInDirectory(args);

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