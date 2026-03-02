using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp;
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
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(fileContent!)).Throws<ArgumentNullException>();

        var act = () => _sut.Analyse(fileContent!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_FileContentOnlyContainsComments_ReturnsExpectedResult()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.OnlyCommentsFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.OnlyCommentsFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.OnlyCommentsFile);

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
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(pythonCode)).Throws<InvalidDataException>();

        var act = () => _sut.Analyse(pythonCode);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_WhenFileContentHasSyntaxErrors_Throws()
    {
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.SyntaxErrorFile)).Throws<InvalidDataException>();

        var act = () => _sut.Analyse(TestCodeProvider.SyntaxErrorFile);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasLowComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.IdealComplexityFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.IdealComplexityFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.IdealComplexityFile);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasMediumComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.AcceptableComplexityFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.AcceptableComplexityFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.AcceptableComplexityFile);

        actual.Score.Should().Be(ApgarScore.Acceptable);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasHighComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.PoorComplexityFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.PoorComplexityFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.PoorComplexityFile);

        actual.Score.Should().Be(ApgarScore.Poor);
    }
}