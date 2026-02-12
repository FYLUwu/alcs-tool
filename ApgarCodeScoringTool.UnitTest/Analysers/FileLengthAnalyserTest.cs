using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class FileLengthAnalyserTest
{
    [SetUp]
    public void SetUp()
    {
        _sut = new FileLengthAnalyser();
    }

    private FileLengthAnalyser _sut;

    [Test]
    public void FileLengthAnalyser_OnFileUnderTwoHundredLines_ReturnsIdealResult()
    {
        var actual = _sut.Analyse(TestCodeProvider.IdealFile);

        actual.Score.Should().Be(ApgarScore.Ideal); // ToDO: maybe implement enum for apgar score
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverTwoHundredAndUnderFiveHundredLines_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.AcceptableFile);

        actual.Score.Should().Be(ApgarScore.Acceptable);
    }

    [Test]
    public void FileLengthAnalyser_OnFileOverFiveHundredLines_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.PoorFile);

        actual.Score.Should().Be(ApgarScore.Poor);
    }

    [TestCase(null)]
    [TestCase("    ")]
    public void FileLengthAnalyser_FileContentIsNullOrWhitespace_Throws(string? fileContent)
    {
        var action = () => _sut.Analyse(fileContent!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void FileLengthAnalyser_FileContentOnlyContainsComments_ReturnsExpectedResult()
    {
        const string onlyCommentsContent = """
                                             // Comment0
                                             // Comment1
                                             // Comment2
                                             // Comment3
                                             // Comment4
                                             // Comment5
                                             // Comment6
                                           """;

        var actual = _sut.Analyse(onlyCommentsContent);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void FileLengthAnalyser_FileContentIsDifferentLanguage_Throws()
    {
        const string pythonCode = """
                                    class program:
                                        
                                        def calculate():
                                            calculation = 1 + 2
                                            return calculation
                                        
                                        def print():
                                            num = calculate()
                                            print(num)
                                  """;

        var act = () => _sut.Analyse(pythonCode);

        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void FileLengthAnalyser_FileContentHasSyntaxErrors_ReturnsExpectedResult()
    {
        const string syntaxErrorCode = """
                                        namespace ApgarCodeScoringTool.Models;
                                       
                                        public class AnalyserResult
                                        {
                                           public required string AnalyserName { get; init;
                                           public int Score { get; init; }
                                        }
                                       """;

        var act = () => _sut.Analyse(syntaxErrorCode);

        act.Should().Throw<InvalidOperationException>();
    }
}