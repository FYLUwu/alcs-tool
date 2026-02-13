namespace CodeAnalyzerTest;
// This is a single line comment - should be ignored

/* This is a multi-line comment
   It spans multiple lines
   All of these should be ignored */

/// <summary>
///     XML Documentation comment
///     Also should be ignored
/// </summary>
public class IdealLengthFile
{
    private int _counter;
    private readonly List<string> _items;
    private string _name;

    // Constructor comment
    public IdealLengthFile(string name)
    {
        _name = name;
        _items = new List<string>();
    }

    /// <summary>
    ///     Adds an item to the list
    /// </summary>
    public void AddItem(string item)
    {
        // Validate input
        if (string.IsNullOrEmpty(item)) throw new ArgumentException("Item cannot be empty");

        _items.Add(item); // Inline comment - line still counts
        _counter++;
    }

    /* Another multi-line comment
       explaining the next method */
    public int GetCount()
    {
        return _counter;
    }

    public int Foo()
    {
        return _counter;
    }

    public void ProcessItems()
    {
        foreach (var item in _items) Console.WriteLine(item);

        // Empty lines above and below


        if (_counter > 10) Console.WriteLine("Many items");
    }
}

// End of file comment