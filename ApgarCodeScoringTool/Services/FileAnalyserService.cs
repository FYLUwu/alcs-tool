using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Services;

public class FileAnalyserService : IFileAnalyserService
{
    private readonly IEnumerable<ICodeAnalyser> _analysers;
    private readonly IAnalysisReportBuilder _analysisReportBuilder;

    public FileAnalyserService(IEnumerable<ICodeAnalyser> analysers, IAnalysisReportBuilder analysisReportBuilder)
    {
        _analysers = analysers;
        _analysisReportBuilder = analysisReportBuilder;
    }

    public AnalysisReport Analyse(string fileName, string fileContent)
    {
        List<AnalyserResult> results = [];

        results.AddRange(_analysers.Select(analyser => analyser.Analyse(fileContent)));

        var report = _analysisReportBuilder.Build(results, fileName);

        return report;
    }
}