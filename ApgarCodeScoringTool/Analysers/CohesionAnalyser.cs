using System.Text;
using ApgarCodeScoringTool.Models;

namespace ApgarCodeScoringTool.Analysers;

public class CohesionAnalyser : ICodeAnalyser // ToDo: funktioniert noch nicht richtig
{
    private const double ExcellentThreshold = 0.33;
    private const double AcceptableThreshold = 0.66;

    public string AnalyserName => "Cohesion";

    public SingleAnalyserResult Analyse(string fileContent)
    {
        var classData = ParseClassData(fileContent);

        if (classData.Methods.Count == 0 || classData.Fields.Count == 0)
            return new SingleAnalyserResult
            {
                AnalyserName = AnalyserName,
                Score = 2
            };

        var lcom = CalculateLcom(classData);
        var score = CalculateScore(lcom);

        return new SingleAnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = score
        };
    }

    private static double CalculateLcom(ClassData classData)
    {
        var methodCount = classData.Methods.Count;
        var fieldCount = classData.Fields.Count;

        var totalFieldAccesses =
            classData.Methods.Sum(method => classData.Fields.Count(field => method.AccessedFields.Contains(field)));

        var cohesionRatio = (double)totalFieldAccesses / (methodCount * fieldCount);
        var lcom = 1 - cohesionRatio;

        return Math.Max(0, Math.Min(1, lcom));
    }

    private ClassData ParseClassData(string fileContent)
    {
        var classData = new ClassData();

        var cleanContent = RemoveCommentsAndStrings(fileContent);
        classData.Fields = ExtractFields(cleanContent);
        classData.Methods = ExtractMethods(cleanContent, classData.Fields);

        return classData;
    }

    private static List<string> ExtractFields(string content)
    {
        var fields = new HashSet<string>();
        var lines = content.Split('\n');

        foreach (var line in lines)
        {
            var trimmed = line.Trim();

            if ((trimmed.StartsWith("private ") ||
                 trimmed.StartsWith("public ") ||
                 trimmed.StartsWith("protected ") ||
                 trimmed.StartsWith("internal ")) &&
                !trimmed.Contains("(") &&
                !trimmed.Contains("get;") &&
                !trimmed.Contains("const ") &&
                trimmed.Contains(";"))
            {
                var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    var fieldName = parts[2].TrimEnd(';', '=', ' ');
                    if (!string.IsNullOrWhiteSpace(fieldName)) fields.Add(fieldName);
                }
            }
        }

        return fields.ToList();
    }

    private List<MethodData> ExtractMethods(string content, List<string> fields)
    {
        var methods = new List<MethodData>();
        var lines = content.Split('\n');

        MethodData currentMethod = null;
        var braceDepth = 0;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            // Detect method start (contains '(' and ')' but not property accessors)
            if (line.Contains("(") && line.Contains(")") &&
                !line.Contains("get;") && !line.Contains("set;") &&
                (line.Contains("void ") || line.Contains("int ") ||
                 line.Contains("string ") || line.Contains("bool ") ||
                 line.Contains("public ") || line.Contains("private ")))
            {
                currentMethod = new MethodData
                {
                    Name = ExtractMethodName(line)
                };
                methods.Add(currentMethod);
            }

            // Track brace depth to know when we're inside a method
            braceDepth += line.Count(c => c == '{');
            braceDepth -= line.Count(c => c == '}');

            // If we're inside a method, check for field accesses
            if (currentMethod != null && braceDepth > 0)
                foreach (var field in fields)
                    // Check if this line accesses the field
                    if (ContainsFieldAccess(line, field))
                        currentMethod.AccessedFields.Add(field);

            // Method ended
            if (currentMethod != null && braceDepth == 0) currentMethod = null;
        }

        return methods;
    }

    private string ExtractMethodName(string line)
    {
        var parenIndex = line.IndexOf('(');
        if (parenIndex > 0)
        {
            var beforeParen = line.Substring(0, parenIndex).Trim();
            var parts = beforeParen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[^1] : "UnknownMethod";
        }

        return "UnknownMethod";
    }

    private bool ContainsFieldAccess(string line, string fieldName)
    {
        // Check for field usage patterns:
        // - Direct access: _fieldName or this._fieldName
        // - Assignment: _fieldName =
        // - Method call on field: _fieldName.Method()

        var index = 0;
        while ((index = line.IndexOf(fieldName, index)) != -1)
        {
            // Check if it's a whole word (not part of another identifier)
            var validStart = index == 0 ||
                             (!char.IsLetterOrDigit(line[index - 1]) && line[index - 1] != '_');
            var validEnd = index + fieldName.Length >= line.Length ||
                           (!char.IsLetterOrDigit(line[index + fieldName.Length]) &&
                            line[index + fieldName.Length] != '_');

            if (validStart && validEnd) return true;

            index++;
        }

        return false;
    }

    private string RemoveCommentsAndStrings(string content)
    {
        var result = new StringBuilder();
        var inString = false;
        var inSingleLineComment = false;
        var inMultiLineComment = false;
        var previousChar = '\0';

        for (var i = 0; i < content.Length; i++)
        {
            var currentChar = content[i];
            var nextChar = i + 1 < content.Length ? content[i + 1] : '\0';

            if (!inString && currentChar == '/' && nextChar == '*')
            {
                inMultiLineComment = true;
                i++;
                continue;
            }

            if (inMultiLineComment && currentChar == '*' && nextChar == '/')
            {
                inMultiLineComment = false;
                i++;
                continue;
            }

            if (!inString && currentChar == '/' && nextChar == '/')
            {
                inSingleLineComment = true;
                continue;
            }

            if (inSingleLineComment && currentChar == '\n')
            {
                inSingleLineComment = false;
                result.Append(currentChar);
                continue;
            }

            if (currentChar == '"' && previousChar != '\\')
            {
                inString = !inString;
                previousChar = currentChar;
                continue;
            }

            if (!inString && !inSingleLineComment && !inMultiLineComment) result.Append(currentChar);

            previousChar = currentChar;
        }

        return result.ToString();
    }

    private int CalculateScore(double lcom)
    {
        // Lower LCOM = better cohesion
        // LCOM ranges from 0 (perfect) to 1 (no cohesion)
        if (lcom <= ExcellentThreshold)
            return 2; // High cohesion - excellent
        if (lcom <= AcceptableThreshold)
            return 1; // Moderate cohesion - acceptable
        return 0; // Low cohesion - needs refactoring
    }

    // Supporting data structures
    private class ClassData
    {
        public List<string> Fields { get; set; } = new();
        public List<MethodData> Methods { get; set; } = new();
    }

    private class MethodData
    {
        public string Name { get; set; }
        public HashSet<string> AccessedFields { get; } = new();
    }
}