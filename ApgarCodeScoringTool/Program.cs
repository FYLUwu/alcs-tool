using System.CommandLine;
using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Models;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ApgarCodeScoringTool;

public abstract class Program
{
    public static int Main(string[] args)
    {
        Argument<string> filePath = new("Filepath to analyse")
        {
            Description = "File or Directory to analyse."
        };
        Option<bool> quietOption = new("--quiet", "-q")
        {
            Description = "Use short output."
        };

        var rootCommand = new RootCommand();
        rootCommand.Arguments.Add(filePath);
        rootCommand.Options.Add(quietOption);

        rootCommand.SetAction(parseResult =>
        {
            var parsedFilePath = parseResult.GetValue(filePath);
            var parsedQuietOption = parseResult.GetValue(quietOption);

            parsedFilePath = parsedFilePath is "." or null or ""
                ? Directory.GetCurrentDirectory()
                : parsedFilePath;

            var options = new AppOptions(parsedFilePath, parsedQuietOption);

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((_, services) => { ConfigureServices(services); })
                .Build();

            var app = host.Services.GetRequiredService<IApp>();
            app.Run(options);

            return 0;
        });

        return rootCommand.Parse(args).Invoke();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IAnalysisReportBuilder, AnalysisReportBuilder>();
        services.AddSingleton<IApp, App>();
        services.AddSingleton<IConsoleUi, ConsoleUi>();
        services.AddSingleton<IFileAnalyserService, FileAnalyserService>();
        services.AddSingleton<IFilePathService, FilePathService>();
        services.AddSingleton<ISyntaxTreeService, SyntaxTreeService>();
        services.AddSingleton<IDirectoryService, DirectoryService>();

        services.AddTransient<ICodeAnalyser, CohesionAnalyser>();
        services.AddTransient<ICodeAnalyser, CyclomaticComplexityAnalyser>();
        services.AddTransient<ICodeAnalyser, FileLengthAnalyser>();
        services.AddTransient<ICodeAnalyser, NumberOfPublicMethodsAnalyser>();
        services.AddTransient<ICodeAnalyser, DepthOfNestingAnalyser>();
    }
}