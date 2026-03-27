using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;
using Moq;

namespace ApgarCodeScoringTool.Tests;

[TestFixture]
public class AppTests
{
    [SetUp]
    public void SetUp()
    {
        _fileAnalyserService = new Mock<IFileAnalyserService>();
        _consoleUi = new Mock<IConsoleUi>();
        _filePathService = new Mock<IFilePathService>();
        _directoryService = new Mock<IDirectoryService>();

        _app = new App(
            _fileAnalyserService.Object,
            _consoleUi.Object,
            _filePathService.Object,
            _directoryService.Object);
    }

    private Mock<IFileAnalyserService> _fileAnalyserService;
    private Mock<IConsoleUi> _consoleUi;
    private Mock<IFilePathService> _filePathService;
    private Mock<IDirectoryService> _directoryService;
    private App _app;

    [Test]
    public void Run_WithASingleFile_AnalysesAndDisplaysThatFile()
    {
        var folderPath = @"C:\some\folder";
        var filePath = @"C:\some\folder\MyClass.cs";
        var fileName = "MyClass.cs";
        var fileContent = "public class MyClass {}";
        var report = new AnalysisReport
            { FileName = "fileName", SingleResults = [new AnalyserResult { AnalyserName = "analyserName" }] };

        _directoryService
            .Setup(d => d.GetAllFilesInDirectory(folderPath))
            .Returns([filePath]);

        _filePathService
            .Setup(f => f.GetFileName(filePath))
            .Returns(fileName);

        _filePathService
            .Setup(f => f.GetFileContent(filePath))
            .Returns(fileContent);

        _fileAnalyserService
            .Setup(a => a.Analyse(fileName, fileContent))
            .Returns(report);

        _app.Run(folderPath, false);

        _consoleUi.Verify(ui => ui.DisplayResults(report, false), Times.Once);
    }

    [Test]
    public void Run_WithMultipleFiles_AnalysesAndDisplaysEachFile()
    {
        var folderPath = @"C:\some\folder";
        var files = new[]
        {
            (@"C:\some\folder\Foo.cs", "Foo.cs", "public class Foo {}"),
            (@"C:\some\folder\Bar.cs", "Bar.cs", "public class Bar {}")
        };

        _directoryService
            .Setup(d => d.GetAllFilesInDirectory(folderPath))
            .Returns(files.Select(f => f.Item1).ToArray());

        foreach (var (path, name, content) in files)
        {
            _filePathService.Setup(f => f.GetFileName(path)).Returns(name);
            _filePathService.Setup(f => f.GetFileContent(path)).Returns(content);
            _fileAnalyserService.Setup(a => a.Analyse(name, content)).Returns(new AnalysisReport
                { FileName = "fileName", SingleResults = [new AnalyserResult { AnalyserName = "analyserName" }] });
        }

        _app.Run(folderPath, false);

        _consoleUi.Verify(ui => ui.DisplayResults(It.IsAny<AnalysisReport>(), false), Times.Exactly(2));
    }

    [Test]
    public void Run_WhenDirectoryServiceThrows_DisplaysTheError()
    {
        var folderPath = @"C:\missing\folder";
        var exception = new DirectoryNotFoundException("Folder not found");

        _directoryService
            .Setup(d => d.GetAllFilesInDirectory(folderPath))
            .Throws(exception);

        _app.Run(folderPath, false);

        _consoleUi.Verify(ui => ui.DisplayError(exception), Times.Once);
    }

    [Test]
    public void Run_WhenIsQuietIsTrue_PassesQuietFlagThroughToDisplay()
    {
        var folderPath = @"C:\some\folder";
        var filePath = @"C:\some\folder\MyClass.cs";
        var report = new AnalysisReport
            { FileName = "fileName", SingleResults = [new AnalyserResult { AnalyserName = "analyserName" }] };
        ;

        _directoryService
            .Setup(d => d.GetAllFilesInDirectory(folderPath))
            .Returns([filePath]);

        _filePathService.Setup(f => f.GetFileName(filePath)).Returns("MyClass.cs");
        _filePathService.Setup(f => f.GetFileContent(filePath)).Returns("public class MyClass {}");
        _fileAnalyserService.Setup(a => a.Analyse(It.IsAny<string>(), It.IsAny<string>())).Returns(report);

        _app.Run(folderPath, true);

        _consoleUi.Verify(ui => ui.DisplayResults(report, true), Times.Once);
    }

    [Test]
    public void Run_WithAnEmptyDirectory_DisplaysNothing()
    {
        _directoryService
            .Setup(d => d.GetAllFilesInDirectory(It.IsAny<string>()))
            .Returns([]);

        _app.Run(@"C:\empty\folder", false);

        _consoleUi.Verify(ui => ui.DisplayResults(It.IsAny<AnalysisReport>(), It.IsAny<bool>()), Times.Never);
    }
}