using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;
using AwesomeAssertions;
using Moq;

namespace ApgarCodeScoringTool.UnitTest;

[TestFixture]
public class AppTest
{
    private Mock<IFileAnalyserService> _fileAnalyserService;
    private Mock<IConsoleUi> _consoleUi;
    private Mock<IFilePathService> _filePathService;
    private Mock<IDirectoryService> _directoryService;

    private App _sut;

    [SetUp]
    public void Setup()
    {
        _fileAnalyserService = new Mock<IFileAnalyserService>();
        _consoleUi = new Mock<IConsoleUi>();
        _filePathService = new Mock<IFilePathService>();
        _directoryService = new Mock<IDirectoryService>();

        _sut = new App(_fileAnalyserService.Object, _consoleUi.Object, _filePathService.Object,
            _directoryService.Object);

        _filePathService.Setup(x => x.GetFileName(It.IsAny<string>())).Returns("fileName");
        _filePathService.Setup(x => x.GetFileContent(It.IsAny<string>())).Returns("fileContent");
        _directoryService.Setup(x => x.GetAllFilesInDirectory(It.IsAny<string[]>())).Returns(["file1"]);

        _fileAnalyserService.Setup(x => x.Analyse(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new Mock<AnalysisReport>().Object);
    }

    [Test]
    public void Run_OnSuccessWithDirectoryToAnalyse_CallsCorrectMethod()
    {
        string[] args = [@"data\"];

        _sut.Run(args);

        _consoleUi.Verify(x => x.DisplayResults(It.IsAny<AnalysisReport>()), Times.Once);
    }

    [Test]
    public void Run_OnSuccessWithSingleFileToAnalyse_CallsCorrectMethod()
    {
        string[] args = ["data.cs"];

        _sut.Run(args);

        _consoleUi.Verify(x => x.DisplayResults(It.IsAny<AnalysisReport>()), Times.Once);
    }

    [Test]
    public void Run_OnException_HandlesException()
    {
        _filePathService.Setup(x => x.GetFileName(It.IsAny<string>())).Throws<Exception>();

        var act = () => _sut.Run(It.IsAny<string[]>());

        act.Should().NotThrow();
        _consoleUi.Verify(x => x.DisplayError(It.IsAny<Exception>()), Times.Once);
    }
}