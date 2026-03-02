using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UnitTest.TestHelper;
using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp;
using Moq;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class CohesionAnalyserTest
{
    [SetUp]
    public void SetUp()
    {
        _syntaxTreeService = new Mock<ISyntaxTreeService>();
        _sut = new CohesionAnalyser(_syntaxTreeService.Object);
    }

    private CohesionAnalyser _sut;
    private Mock<ISyntaxTreeService> _syntaxTreeService;

    [TestCase(null)]
    [TestCase("    ")]
    public void CohesionAnalyser_WhenFileContentIsNullOrEmpty_Throws(string? fileContent)
    {
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(fileContent!)).Throws<ArgumentNullException>();

        var act = () => _sut.Analyse(fileContent!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void CohesionAnalyser_FileContentOnlyContainsComments_ReturnsExpectedResult()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.OnlyCommentsFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.OnlyCommentsFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.OnlyCommentsFile);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CohesionAnalyser_FileContentIsDifferentLanguage_Throws()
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
    public void CohesionAnalyser_WhenFileContentHasSyntaxErrors_Throws()
    {
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.SyntaxErrorFile)).Throws<InvalidDataException>();

        var act = () => _sut.Analyse(TestCodeProvider.SyntaxErrorFile);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CohesionAnalyser_fileContentHasLowComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.IdealCohesionFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.IdealCohesionFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.IdealCohesionFile);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CohesionAnalyser_fileContentHasMediumComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.AcceptableCohesionFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.AcceptableCohesionFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.AcceptableCohesionFile);

        actual.Score.Should().Be(ApgarScore.Acceptable);
    }

    [Test]
    public void CohesionAnalyser_fileContentHasHighComplexity_ReturnsExpected()
    {
        var tree = CSharpSyntaxTree.ParseText(TestCodeProvider.PoorCohesionFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(TestCodeProvider.PoorCohesionFile)).Returns(tree);

        var actual = _sut.Analyse(TestCodeProvider.PoorCohesionFile);

        actual.Score.Should().Be(ApgarScore.Poor);
    }

    [Test]
    public void CohesionAnalyser_OnEmptyFile_ReturnsExpected()
    {
        const string emptyFile = "";
        var tree = CSharpSyntaxTree.ParseText(emptyFile);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(emptyFile)).Returns(tree);

        var actual = _sut.Analyse(emptyFile);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CohesionAnalyser_OnEmptyClass_ReturnsExpected()
    {
        const string emptyClass = "public class Program {}";
        var tree = CSharpSyntaxTree.ParseText(emptyClass);
        _syntaxTreeService.Setup(x => x.GetSyntaxTree(emptyClass)).Returns(tree);

        var actual = _sut.Analyse(emptyClass);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }
}