public class IdealComplexityFile
{
    public void Method1(int x)
    {
        if (x > 0) // Complexity = 2
        {
            Console.WriteLine(x);
        }
    }

    public void Method2(string name)
    {
        if (string.IsNullOrEmpty(name)) // Complexity = 2
        {
            throw new ArgumentException();
        }
    }

    public void Method3(bool flag)
    {
        if (flag) // Complexity = 2
        {
            Console.WriteLine();
        }
    }

    public int Method4(int a, int b)
    {
        return a + b; // Complexity = 1
    }
}