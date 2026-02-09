using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public interface ICodeAnalyser
{
    string AnalyserName { get; }
    SingleAnalyserResult Analyse(string filePath);
}