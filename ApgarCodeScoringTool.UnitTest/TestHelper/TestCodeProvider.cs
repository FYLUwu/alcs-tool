using System.Reflection;

namespace ApgarCodeScoringTool.UnitTest.TestHelper;

public static class TestCodeProvider
{
    public static string ShortFile => LoadTestFile("ShortFile.cs");
    public static string AcceptableFile => LoadTestFile("AcceptableFile.cs");
    public static string PoorFile => LoadTestFile("PoorFile.cs");

    private static string LoadTestFile(string fileName)
    {
        var basePath = Path.Combine(AppContext.BaseDirectory, "TestData");
        var filePath = Path.Combine(basePath, fileName);

        return File.ReadAllText(filePath);
    }
}