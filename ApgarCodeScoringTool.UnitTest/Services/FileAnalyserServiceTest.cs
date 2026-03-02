using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Services;
using Moq;

namespace ApgarCodeScoringTool.UnitTest.Services;

[TestFixture]
public class FileAnalyserServiceTest
{
    private FileAnalyserService _sut;
    private Mock<IEnumerable<ICodeAnalyser>> _analysers;
    private Mock<IAnalysisReportBuilder> _analysisReportBuilder;

    [SetUp]
    public void Setup()
    {
        _analysers = new Mock<IEnumerable<ICodeAnalyser>>();
        _analysisReportBuilder = new Mock<IAnalysisReportBuilder>();
        _sut = new FileAnalyserService(_analysers.Object, _analysisReportBuilder.Object);
    }

    [Test]
    public void Analyse_OnSuccess_ReturnValidReport()
    {

    }
}