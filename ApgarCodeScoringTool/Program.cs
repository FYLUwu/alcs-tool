using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Builders;
using ApgarCodeScoringTool.Services;
using ApgarCodeScoringTool.UI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ApgarCodeScoringTool;

public abstract class Program
{
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((_, services) =>
            {
                ConfigureServices(services, args);
            })
            .Build();

        var app = host.Services.GetRequiredService<IApp>();
        app.Run();
    }

    private static void ConfigureServices(IServiceCollection services, string[] args)
    {
        services.AddSingleton(args);
        services.AddSingleton<IAnalysisReportBuilder, AnalysisReportBuilder>();
        services.AddSingleton<IApp, App>();
        services.AddSingleton<IConsoleUi, ConsoleUi>();
        services.AddSingleton<IFileAnalyserService, FileAnalyserService>();
        services.AddSingleton<IFilePathService, FilePathService>();

        services.AddTransient<ICodeAnalyser, CohesionAnalyser>();
        services.AddTransient<ICodeAnalyser, CyclomaticComplexityAnalyser>();
        services.AddTransient<ICodeAnalyser, FileLengthAnalyser>();
    }
}