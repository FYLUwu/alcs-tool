namespace ApgarCodeScoringTool.UnitTest.TestHelper;

public static class TestCodeProvider
{
    public static string IdealLengthFile => LoadTestFile("IdealLengthFile.cs");
    public static string AcceptableLengthFile => LoadTestFile("AcceptableLengthFile.cs");
    public static string PoorLengthFile => LoadTestFile("PoorLengthFile.cs");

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