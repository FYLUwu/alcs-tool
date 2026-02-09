using System.Text;
using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Services;

public class FileAnalyserService : IFileAnalyserService
{
    private readonly IEnumerable<ICodeAnalyser> _analysers;
    private readonly IAnalysisReportBuilder _analysisReportBuilder;

    // ReSharper disable once ConvertToPrimaryConstructor
    public FileAnalyserService(IEnumerable<ICodeAnalyser> analysers, IAnalysisReportBuilder analysisReportBuilder)
    {
        _analysers = analysers;
        _analysisReportBuilder = analysisReportBuilder;
    }

    public string Analyse(string[] filePath)
    {
        List<AnalysisResult> results = [];

        foreach (var analyser in _analysers)
        {
            var result = analyser.Analyse(filePath.First());
            results.Add(result);
        }

        var report = _analysisReportBuilder.Build(results);

        return report;
    }
}