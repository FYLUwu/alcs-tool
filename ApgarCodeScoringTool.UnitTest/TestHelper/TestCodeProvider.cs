namespace ApgarCodeScoringTool.UnitTest.TestHelper;

public static class TestCodeProvider
{
    public static string IdealFile => LoadTestFile("IdealLengthFile.cs");
    public static string AcceptableFile => LoadTestFile("AcceptableLengthFile.cs");
    public static string PoorFile => LoadTestFile("PoorLengthFile.cs");

    private static string LoadTestFile(string fileName)
    {
        var basePath = Path.Combine(AppContext.BaseDirectory, "TestData");
        var filePath = Path.Combine(basePath, fileName);

        return File.ReadAllText(filePath);
    }
}