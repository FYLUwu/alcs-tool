using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers;

public class DepthOfNestingAnalyser : ICodeAnalyser
{
    private const int ExcellentThreshold = 2;
    private const int AcceptableThreshold = 4;

    private readonly ISyntaxTreeService _syntaxTreeService;

    public string AnalyserName => "Depth of Nesting";

    public DepthOfNestingAnalyser(ISyntaxTreeService syntaxTreeService)
    {
        _syntaxTreeService = syntaxTreeService
            ?? throw new ArgumentNullException(nameof(syntaxTreeService));
    }

    public AnalyserResult Analyse(string fileContent)
    {
        if (string.IsNullOrWhiteSpace(fileContent))
        {
            throw new ArgumentNullException(nameof(fileContent));
        }

        var tree = _syntaxTreeService.GetSyntaxTree(fileContent);

        var maxDepth = CalculateMaxNestingDepth(tree);
        var score = CalculateScore(maxDepth);

        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }

    private static int CalculateMaxNestingDepth(SyntaxTree tree)
    {
        var root = tree.GetCompilationUnitRoot();

        var methods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .ToList();

        if (methods.Count == 0)
        {
            return 0;
        }

        var maxDepth = 0;

        foreach (var method in methods)
        {
            var visitor = new NestingDepthVisitor();
            visitor.Visit(method.Body ?? (SyntaxNode)method.ExpressionBody ?? method);

            if (visitor.MaxDepth > maxDepth)
            {
                maxDepth = visitor.MaxDepth;
            }
        }

        return maxDepth;
    }

    private static ApgarScore CalculateScore(int depth) => depth switch
    {
        <= ExcellentThreshold => ApgarScore.Ideal,
        <= AcceptableThreshold => ApgarScore.Acceptable,
        _ => ApgarScore.Poor
    };

    private sealed class NestingDepthVisitor : CSharpSyntaxWalker
    {
        private int _currentDepth;
        public int MaxDepth { get; private set; }

        public override void VisitIfStatement(IfStatementSyntax node)
        {
            Enter();
            base.VisitIfStatement(node);
            Exit();
        }

        public override void VisitElseClause(ElseClauseSyntax node)
        {
            Enter();
            base.VisitElseClause(node);
            Exit();
        }

        public override void VisitForStatement(ForStatementSyntax node)
        {
            Enter();
            base.VisitForStatement(node);
            Exit();
        }

        public override void VisitForEachStatement(ForEachStatementSyntax node)
        {
            Enter();
            base.VisitForEachStatement(node);
            Exit();
        }

        public override void VisitWhileStatement(WhileStatementSyntax node)
        {
            Enter();
            base.VisitWhileStatement(node);
            Exit();
        }

        public override void VisitDoStatement(DoStatementSyntax node)
        {
            Enter();
            base.VisitDoStatement(node);
            Exit();
        }

        public override void VisitSwitchStatement(SwitchStatementSyntax node)
        {
            Enter();
            base.VisitSwitchStatement(node);
            Exit();
        }

        public override void VisitTryStatement(TryStatementSyntax node)
        {
            Enter();
            base.VisitTryStatement(node);
            Exit();
        }

        public override void VisitCatchClause(CatchClauseSyntax node)
        {
            Enter();
            base.VisitCatchClause(node);
            Exit();
        }

        public override void VisitFinallyClause(FinallyClauseSyntax node)
        {
            Enter();
            base.VisitFinallyClause(node);
            Exit();
        }

        private void Enter()
        {
            _currentDepth++;
            if (_currentDepth > MaxDepth)
            {
                MaxDepth = _currentDepth;
            }
        }

        private void Exit()
        {
            _currentDepth--;
        }
    }
}
