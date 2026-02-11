using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Services;

public interface IFileAnalyserService
{
    public AnalysisReport Analyse(string fileName, string fileContent);
}