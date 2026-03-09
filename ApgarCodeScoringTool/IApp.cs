using System.CommandLine;

namespace ApgarCodeScoringTool;

public interface IApp
{
    public void Run(string filePath, bool isQuiet);
}