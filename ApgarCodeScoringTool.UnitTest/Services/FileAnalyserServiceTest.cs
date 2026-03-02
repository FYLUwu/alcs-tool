using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Enums;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using AwesomeAssertions;
using Moq;

namespace ApgarCodeScoringTool.UnitTest.Services;

[TestFixture]
public class FileAnalyserServiceTests
{
    private Mock<IAnalysisReportBuilder> _mockReportBuilder;
    private List<Mock<ICodeAnalyser>> _mockAnalysers;
    private FileAnalyserService _sut;

    [SetUp]
    public void SetUp()
    {
        _mockAnalysers =
        [
            new Mock<ICodeAnalyser>(),
            new Mock<ICodeAnalyser>()
        ];

        _mockReportBuilder = new Mock<IAnalysisReportBuilder>();

        var analysers = _mockAnalysers.Select(m => m.Object);
        _sut = new FileAnalyserService(analysers, _mockReportBuilder.Object);
    }

    [Test]
    public void Analyse_OnSuccess_ReturnExpectedResult()
    {
        const string fileName = "Test.cs";
        const string fileContent = "public class Test {}";
        var analyserResults = new List<AnalyserResult>
        {
            new() { Score = ApgarScore.Ideal, AnalyserName = "Test" },
            new() { Score = ApgarScore.Poor, AnalyserName = "Test2" }
        };
        var expectedReport = new AnalysisReport { FileName = "name", SingleResults = analyserResults };
        _mockAnalysers[0].Setup(a => a.Analyse(fileContent)).Returns(analyserResults[0]);
        _mockAnalysers[1].Setup(a => a.Analyse(fileContent)).Returns(analyserResults[1]);
        _mockReportBuilder.Setup(b => b.Build(It.Is<IEnumerable<AnalyserResult>>(r =>
                r.SequenceEqual(new[] { analyserResults[0], analyserResults[1] })), fileName))
            .Returns(expectedReport);

        var result = _sut.Analyse(fileName, fileContent);

        result.Should().Be(expectedReport);
        _mockAnalysers[0].Verify(a => a.Analyse(fileContent), Times.Once);
        _mockAnalysers[1].Verify(a => a.Analyse(fileContent), Times.Once);
        _mockReportBuilder.Verify(b => b.Build(It.IsAny<IEnumerable<AnalyserResult>>(), fileName), Times.Once);
    }

}