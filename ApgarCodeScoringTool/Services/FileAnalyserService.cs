using System.Text;
using ApgarCodeScoringTool.Analysers;

namespace ApgarCodeScoringTool.Services;

public class FileAnalyserService : IFileAnalyserService
{
    private readonly IFilePathService _filePathService;
    private readonly IEnumerable<ICodeAnalyser> _analysers;

    // ReSharper disable once ConvertToPrimaryConstructor
    public FileAnalyserService(IFilePathService filePathService, IEnumerable<ICodeAnalyser> analysers)
    {
        _filePathService = filePathService;
        _analysers = analysers;
    }

    public string Analyse(string[] filePath)
    {
        var report = 0;

        foreach (var analyser in _analysers)
        {
            var result = analyser.Analyse(filePath.First());
            report = result.Score;
        }

        return report.ToString();
    }
}