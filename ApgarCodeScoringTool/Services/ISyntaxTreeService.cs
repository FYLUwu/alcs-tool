using Microsoft.CodeAnalysis;

namespace ApgarCodeScoringTool.Services;

public interface ISyntaxTreeService
{
    public SyntaxTree GetSyntaxTree(string fileContent);
}