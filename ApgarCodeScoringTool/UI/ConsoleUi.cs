using System.Collections.Concurrent;

namespace ApgarCodeScoringTool.UI;

public class ConsoleUi : IConsoleUi
{
    public void DisplayResults(string file)
    {
        Console.WriteLine(file);
    }
}