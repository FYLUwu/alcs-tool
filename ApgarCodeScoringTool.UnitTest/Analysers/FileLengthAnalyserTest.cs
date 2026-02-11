using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class FileLengthAnalyserTest
{
    private FileLengthAnalyser _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = new FileLengthAnalyser();
    }

    [Test]
    public void FileLengthAnalyser_OnFileUnderTwoHundredLines_ReturnsIdealResult()
    {
        var actual = _sut.Analyse(TestCodeProvider.IdealFile);

        actual.Score.Should().Be(2); // ToDO: maybe implement enum for apgar score
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverTwoHundredAndUnderFiveHundredLines_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.AcceptableFile);

        actual.Score.Should().Be(1);
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverFiveHundredLines_ReturnsExpected()
    {
         var actual = _sut.Analyse(TestCodeProvider.PoorFile);

        actual.Score.Should().Be(0);
    }

    [TestCase(null)]
    [TestCase("    ")]
    public void FileLengthAnalyser_FileContentIsNullOrWhitespace_ReturnsExpectedResult(string? fileContent)
    {
        var actual = _sut.Analyse(fileContent!);

        actual.Score.Should().Be(2); // ToDo should be exception
    }

    // ToDo: File only contains comments

    // ToDO: different language e.g. python

    // ToDo: C# syntax error
}