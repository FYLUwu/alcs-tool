namespace ApgarCodeScoringTool.UnitTest.TestHelper;

public static class TestCodeProvider  // ToDo: Move testData in several folder according to analyser folder structure
{
    public static string IdealLengthFile => LoadTestFile("FileLengthAnalyser/IdealLengthFile.cs");
    public static string AcceptableLengthFile => LoadTestFile("FileLengthAnalyser/AcceptableLengthFile.cs");
    public static string PoorLengthFile => LoadTestFile("FileLengthAnalyser/PoorLengthFile.cs");

    public static string IdealComplexityFile => LoadTestFile("IdealComplexityFile.cs");
    public static string AcceptableComplexityFile => LoadTestFile("AcceptableComplexityFile.cs");
    public static string PoorComplexityFile => LoadTestFile("PoorComplexityFile.cs");

    private static string LoadTestFile(string fileName)
    {
        var basePath = Path.Combine(AppContext.BaseDirectory, "TestData");
        var filePath = Path.Combine(basePath, fileName);

        return File.ReadAllText(filePath);
    }
}