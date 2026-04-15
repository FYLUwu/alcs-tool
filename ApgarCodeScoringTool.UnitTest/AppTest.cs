// using ApgarCodeScoringTool.Models;
// using ApgarCodeScoringTool.Services;
// using ApgarCodeScoringTool.UI;
// using Moq;
//
// namespace ApgarCodeScoringTool.UnitTest;
//
// // AI-generated
// [TestFixture]
// public class AppTests
// {
//     private Mock<IFileAnalyserService> _fileAnalyserService;
//     private Mock<IConsoleUi> _consoleUi;
//     private Mock<IFilePathService> _filePathService;
//     private Mock<IDirectoryService> _directoryService;
//     private App _app;
//
//     private static readonly AnalysisReport AnyReport = new()
//         { FileName = "fileName", SingleResults = [new AnalyserResult { AnalyserName = "analyserName" }] };
//
//     [SetUp]
//     public void SetUp()
//     {
//         _fileAnalyserService = new Mock<IFileAnalyserService>();
//         _consoleUi = new Mock<IConsoleUi>();
//         _filePathService = new Mock<IFilePathService>();
//         _directoryService = new Mock<IDirectoryService>();
//
//         _app = new App(
//             _fileAnalyserService.Object,
//             _consoleUi.Object,
//             _filePathService.Object,
//             _directoryService.Object);
//     }
//
//     [Test]
//     public void Run_WithASingleFile_AnalysesAndDisplaysThatFile()
//     {
//         SetupFile(@"C:\some\folder\MyClass.cs", "MyClass.cs", "public class MyClass {}");
//         _directoryService.Setup(d => d.GetAllFilesInDirectory(@"C:\some\folder"))
//             .Returns([@"C:\some\folder\MyClass.cs"]);
//
//         _app.Run(@"C:\some\folder", false);
//
//         _consoleUi.Verify(ui => ui.DisplayResults(AnyReport, false), Times.Once);
//     }
//
//     [Test]
//     public void Run_WithMultipleFiles_AnalysesAndDisplaysEachFile()
//     {
//         var files = new[]
//         {
//             (@"C:\some\folder\Foo.cs", "Foo.cs", "public class Foo {}"),
//             (@"C:\some\folder\Bar.cs", "Bar.cs", "public class Bar {}")
//         };
//
//         _directoryService.Setup(d => d.GetAllFilesInDirectory(@"C:\some\folder"))
//             .Returns(files.Select(f => f.Item1).ToArray());
//
//         foreach (var (path, name, content) in files)
//             SetupFile(path, name, content);
//
//         _app.Run(@"C:\some\folder", false);
//
//         _consoleUi.Verify(ui => ui.DisplayResults(It.IsAny<AnalysisReport>(), false), Times.Exactly(2));
//     }
//
//     [Test]
//     public void Run_WhenDirectoryServiceThrows_DisplaysTheError()
//     {
//         var exception = new DirectoryNotFoundException("Folder not found");
//         _directoryService.Setup(d => d.GetAllFilesInDirectory(It.IsAny<string>())).Throws(exception);
//
//         _app.Run(@"C:\missing\folder", false);
//
//         _consoleUi.Verify(ui => ui.DisplayError(exception), Times.Once);
//     }
//
//     [Test]
//     public void Run_WhenIsQuietIsTrue_PassesQuietFlagThroughToDisplay()
//     {
//         SetupFile(@"C:\some\folder\MyClass.cs", "MyClass.cs", "public class MyClass {}");
//         _directoryService.Setup(d => d.GetAllFilesInDirectory(@"C:\some\folder"))
//             .Returns([@"C:\some\folder\MyClass.cs"]);
//
//         _app.Run(@"C:\some\folder", true);
//
//         _consoleUi.Verify(ui => ui.DisplayResults(AnyReport, true), Times.Once);
//     }
//
//     [Test]
//     public void Run_WithAnEmptyDirectory_DisplaysNothing()
//     {
//         _directoryService.Setup(d => d.GetAllFilesInDirectory(It.IsAny<string>())).Returns([]);
//
//         _app.Run(@"C:\empty\folder", false);
//
//         _consoleUi.Verify(ui => ui.DisplayResults(It.IsAny<AnalysisReport>(), It.IsAny<bool>()), Times.Never);
//     }
//
//     private void SetupFile(string path, string name, string content)
//     {
//         _filePathService.Setup(f => f.GetFileName(path)).Returns(name);
//         _filePathService.Setup(f => f.GetFileContent(path)).Returns(content);
//         _fileAnalyserService.Setup(a => a.Analyse(name, content)).Returns(AnyReport);
//     }
// }