using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;
using Moq;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class CyclomaticComplexityAnalyserTest
{
    [SetUp]
    public void SetUp()
    {
        _syntaxTreeService = new Mock<ISyntaxTreeService>();
        _sut = new CyclomaticComplexityAnalyser(_syntaxTreeService.Object);
    }

    private CyclomaticComplexityAnalyser _sut;
    private Mock<ISyntaxTreeService> _syntaxTreeService;

    [TestCase(null)]
    [TestCase("    ")]
    public void CyclomaticComplexityAnalyser_WhenFileContentIsNullOrEmpty_Throws(string? fileContent)
    {
        var act = () => _sut.Analyse(fileContent!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_FileContentOnlyContainsComments_ReturnsExpectedResult()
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
    public void CyclomaticComplexityAnalyser_FileContentIsDifferentLanguage_Throws()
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

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_WhenFileContentHasSyntaxErrors_Throws()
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

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasLowComplexity_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.IdealComplexityFile);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasMediumComplexity_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.AcceptableComplexityFile);

        actual.Score.Should().Be(ApgarScore.Acceptable);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasHighComplexity_ReturnsExpected()
    {
        var actual = _sut.Analyse(TestCodeProvider.PoorComplexityFile);

        actual.Score.Should().Be(ApgarScore.Poor);
    }
}