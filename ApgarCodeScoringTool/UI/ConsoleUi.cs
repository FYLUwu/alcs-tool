using System.Collections.Concurrent;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(string file)
    {
        // ToDo: format the report
        Console.WriteLine(file);
    }
}