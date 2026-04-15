using System.CommandLine;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool;

public interface IApp
{
    public void Run(AppOptions options);
}