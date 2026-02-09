using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public interface ICodeAnalyser
{
    string AnalyserName { get; }
    AnalyserResult Analyse(string filePath);
}