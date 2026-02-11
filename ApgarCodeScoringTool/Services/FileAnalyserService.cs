using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Services;

public class FileAnalyserService : IFileAnalyserService
{
    private readonly IEnumerable<ICodeAnalyser> _analysers;
    private readonly IAnalysisReportBuilder _analysisReportBuilder;
    private readonly IFilePathService _filePathService;

    public FileAnalyserService(IEnumerable<ICodeAnalyser> analysers, IAnalysisReportBuilder analysisReportBuilder,
        IFilePathService filePathService)
    {
        _analysers = analysers;
        _analysisReportBuilder = analysisReportBuilder;
        _filePathService = filePathService;
    }

    public AnalysisReport Analyse(string fileName)
    {
        List<AnalyserResult> results = [];

        var fileContent = _filePathService.GetFileContent(fileName);
        foreach (var analyser in _analysers)
        {
            var result = analyser.Analyse(fileContent);
            results.Add(result);
        }

        var report = _analysisReportBuilder.Build(results, fileName);

        return report;
    }
}