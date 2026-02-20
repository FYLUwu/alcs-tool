using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers.Visitors;

internal sealed class NestingDepthVisitor : CSharpSyntaxWalker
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
