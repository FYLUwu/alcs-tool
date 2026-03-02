namespace ApgarCodeScoringTool.UnitTest.TestHelper;

public static class TestCodeProvider  // ToDo: Move testData in several folder according to analyser folder structure
{
    public static string IdealLengthFile => LoadTestFile("FileLengthAnalyser/IdealLengthFile.cs");
    public static string AcceptableLengthFile => LoadTestFile("FileLengthAnalyser/AcceptableLengthFile.cs");
    public static string PoorLengthFile => LoadTestFile("FileLengthAnalyser/PoorLengthFile.cs");

    public static string IdealComplexityFile => LoadTestFile("CyclomaticComplexityAnalyser/IdealComplexityFile.cs");
    public static string AcceptableComplexityFile => LoadTestFile("CyclomaticComplexityAnalyser/AcceptableComplexityFile.cs");
    public static string PoorComplexityFile => LoadTestFile("CyclomaticComplexityAnalyser/PoorComplexityFile.cs");

    public static string IdealCohesionFile => LoadTestFile("CohesionAnalyser/IdealCohesionFile.cs");
    public static string AcceptableCohesionFile => LoadTestFile("CohesionAnalyser/AcceptableCohesionFile.cs");
    public static string PoorCohesionFile => LoadTestFile("CohesionAnalyser/PoorCohesionFile.cs");

    public static string OnlyCommentsFile => LoadTestFile("Common/OnlyCommentsFile.cs");
    public static string SyntaxErrorFile => LoadTestFile("Common/SyntaxErrorFile.cs");

    private static string LoadTestFile(string fileName)
    {
        var basePath = Path.Combine(AppContext.BaseDirectory, "TestData");
        var filePath = Path.Combine(basePath, fileName);

        return File.ReadAllText(filePath);
    }
}