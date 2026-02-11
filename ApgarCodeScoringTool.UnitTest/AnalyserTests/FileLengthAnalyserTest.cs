using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;

namespace ApgarCodeScoringTool.UnitTest.AnalyserTests;

[TestFixture]
public class FileLengthAnalyserTest
{
    private const string AnalyserName = "LoC";

    private readonly string _mediumTestCode = TestCodeProvider.AcceptableFile;
    private readonly string _longTestCode = TestCodeProvider.PoorFile;
    private static string _shortTestCode = TestCodeProvider.PoorFile;


    private static readonly AnalyserResult IdealResult = new()
    {
        AnalyserName = AnalyserName,
        Score = 2
    };

    private FileLengthAnalyser _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = new FileLengthAnalyser();
    }

    [Test]
    public void FileLengthAnalyser_OnFileUnderTwoHundredLines_ReturnsIdealResult()
    {
        var expected = IdealResult;

        var actual = _sut.Analyse(_shortTestCode);

        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverTwoHundredAndUnderFiveHundredLines_ReturnsExpected()
    {
        var expected = new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = 1
        };

        var actual = _sut.Analyse(_mediumTestCode);

        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverFiveHundredLines_ReturnsExpected()
    {
        var expected = new AnalyserResult
        {
            AnalyserName = AnalyserName,
            Score = 0
        };

        var actual = _sut.Analyse(_longTestCode);

        actual.Should().BeEquivalentTo(expected);
    }

    [TestCase(null)]
    [TestCase("    ")]
    public void FileLengthAnalyser_FileContentIsNullOrWhitespace_ReturnsExpectedResult(string? fileContent)
    {
        _shortTestCode = fileContent!;
        var expected = IdealResult;

        var actual = _sut.Analyse(_shortTestCode);

        actual.Should().BeEquivalentTo(expected);
    }
}