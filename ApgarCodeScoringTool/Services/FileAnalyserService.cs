using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Services;

public class FileAnalyserService : IFileAnalyserService
{
    private readonly IEnumerable<ICodeAnalyser> _analysers;
    private readonly IAnalysisReportBuilder _analysisReportBuilder;
    private readonly IFilePathService _filePathService;

    // ReSharper disable once ConvertToPrimaryConstructor
    public FileAnalyserService(IEnumerable<ICodeAnalyser> analysers, IAnalysisReportBuilder analysisReportBuilder,
        IFilePathService filePathService)
    {
        _analysers = analysers;
        _analysisReportBuilder = analysisReportBuilder;
        _filePathService = filePathService;
    }

    public AnalysisReport Analyse(string[] filePath)
    {
        List<SingleAnalyserResult> results = [];

        foreach (var analyser in _analysers)
        {
            var result = analyser.Analyse(filePath.First());
            results.Add(result);
        }

        var fileName = _filePathService.GetFileName(filePath.First());
        var report = _analysisReportBuilder.Build(results, fileName);

        return report;
    }
}