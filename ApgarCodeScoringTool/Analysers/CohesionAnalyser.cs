using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ApgarCodeScoringTool.Analysers;

public class CohesionAnalyser : ICodeAnalyser
{
    private const double ExcellentThreshold = 0.33;
    private const double AcceptableThreshold = 0.66;

    public string AnalyserName => "Class Cohesion (LCOM)";

    public AnalyserResult Analyse(string fileContent)
    {
        if (string.IsNullOrWhiteSpace(fileContent))
        {
            throw new ArgumentNullException(nameof(fileContent));
        }

        var tree = CSharpSyntaxTree.ParseText(fileContent);

        if (HasErrors(tree))
        {
            throw new InvalidDataException(nameof(tree));
        }

        var lcom = CalculateLcom(tree);
        var score = CalculateScore(lcom);

        return CreateResult(score);
    }

    private static bool HasErrors(SyntaxTree tree)
    {
        var diagnostics = tree.GetDiagnostics();
        var hasErrors = diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
        return hasErrors;
    }

    private static double CalculateLcom(SyntaxTree tree)
    {
        var root = tree.GetCompilationUnitRoot();
        var classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList();

        if (classes.Count == 0)
        {
            return 0;
        }

        var mainClass = classes.First(); // ToDo: Was wenn der Code so "schlecht" ist, dass mehrere wichtige Klassen in einer Datei sind?
        return CalculateClassLcom(mainClass);
    }

    private static double CalculateClassLcom(ClassDeclarationSyntax classDeclaration)
    {
        var fields = GetInstanceFields(classDeclaration);
        var methods = GetMethods(classDeclaration);

        var fieldCount = fields.Count;
        var methodCount = methods.Count;

        if (fieldCount == 0 || methodCount == 0)
        {
            return 0;
        }

        var totalFieldAccesses = GetTotalFieldAccesses(methods, fields);

        var cohesionRatio = (double)totalFieldAccesses / (methodCount * fieldCount);
        var lcom = 1 - cohesionRatio;

        var limitedLcomValue = Math.Max(0, Math.Min(1, lcom));
        return limitedLcomValue;
    }

    private static int GetTotalFieldAccesses(List<MethodDeclarationSyntax> methods, List<string> fields)
    {
        var totalFieldAccesses = 0;

        foreach (var method in methods)
        {
            totalFieldAccesses += fields.Count
                (field => MethodAccessesField(method, field));
        }

        return totalFieldAccesses;
    }

    private static List<string> GetInstanceFields(ClassDeclarationSyntax classDeclaration)
    {
        var fields = new List<string>();

        var fieldDeclarations = classDeclaration.Members
            .OfType<FieldDeclarationSyntax>()
            .Where(f => !f.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword) ||   // ToDo: refactor
                                               m.IsKind(SyntaxKind.ConstKeyword)));

        foreach (var fieldDeclaration in fieldDeclarations)
        {
            foreach (var variable in fieldDeclaration.Declaration.Variables)
            {
                fields.Add(variable.Identifier.Text);
            }
        }

        return fields;
    }

    private static List<MethodDeclarationSyntax> GetMethods(ClassDeclarationSyntax classDeclaration)
    {
        return classDeclaration.Members
            .OfType<MethodDeclarationSyntax>()
            .Where(m => !m.Modifiers.Any(mod => mod.IsKind(SyntaxKind.StaticKeyword)))
            .ToList();
    }

    private static bool MethodAccessesField(MethodDeclarationSyntax method, string fieldName)
    {
        var identifiers = method.DescendantNodes()
            .OfType<IdentifierNameSyntax>()
            .Select(i => i.Identifier.Text);

        return identifiers.Contains(fieldName);
    }

    private static ApgarScore CalculateScore(double lcom)
    {
        return lcom switch
        {
            <= ExcellentThreshold => ApgarScore.Ideal,
            <= AcceptableThreshold => ApgarScore.Acceptable,
            _ => ApgarScore.Poor
        };
    }

    private AnalyserResult CreateResult(ApgarScore score)
    {
        return new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }
}
