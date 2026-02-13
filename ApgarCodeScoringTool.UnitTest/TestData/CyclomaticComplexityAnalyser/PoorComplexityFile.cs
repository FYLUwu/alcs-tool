public class PoorComplexityFile
{
    public void Method1_IfAndElse(int x)
    {
        if (x > 0) // IfStatement
            Console.WriteLine("Positive");
        else // ElseClause
            Console.WriteLine("Negative");
    }

    public string Method2_TernaryAndCoalesce(int? value, string fallback)
    {
        var result = value > 10 ? "High" : "Low"; // ConditionalExpression (ternary)
        var name = fallback ?? "Default"; // CoalesceExpression (??)
        return result;
    }

    public void Method3_Loops(List<int> numbers)
    {
        for (var i = 0; i < 10; i++) // ForStatement
            Console.WriteLine(i);

        foreach (var num in numbers) // ForEachStatement
            Console.WriteLine(num);

        var counter = 0;
        while (counter < 5) // WhileStatement
            counter++;

        do // DoStatement
        {
            counter--;
        } while (counter > 0);
    }

    public void Method4_Switch(int value)
    {
        switch (value)
        {
            case 1: // CaseSwitchLabel + SwitchSection
                Console.WriteLine("One");
                break;
            case 2: // CaseSwitchLabel + SwitchSection
                Console.WriteLine("Two");
                break;
            case 3: // CaseSwitchLabel + SwitchSection
                Console.WriteLine("Three");
                break;
            default: // SwitchSection
                Console.WriteLine("Other");
                break;
        }
    }

    public void Method5_ExceptionHandling()
    {
        try
        {
            throw new Exception();
        }
        catch (InvalidOperationException ex) // CatchClause
        {
            Console.WriteLine("Invalid");
        }
        catch (ArgumentException ex) // CatchClause
        {
            Console.WriteLine("Argument");
        }
        catch (Exception ex) // CatchClause
        {
            Console.WriteLine("General");
        }
    }

    public bool Method6_LogicalOperators(int x, bool flag, string name)
    {
        if (x > 0 && flag) // IfStatement + LogicalAndExpression
            return true;

        if (name == null || name.Length == 0) // IfStatement + LogicalOrExpression
            return false;

        return (x > 10 && x < 100) || flag; // LogicalAndExpression + LogicalOrExpression
    }

    public void Method7_Combined(Order order, User user)
    {
        if (order != null && user != null) // If + &&
        {
            if (order.Amount > 100) // If
            {
                var discount = user.IsPremium ? 0.2 : 0.1; // Ternary

                foreach (var item in order.Items) // ForEach
                    if (item.IsValid) // If
                        Console.WriteLine();
                    else // Else
                        Console.WriteLine();
                ;
            }
            else if (order.Amount > 50) // If (else if = if)
            {
                Console.WriteLine();
            }

            try
            {
                Console.WriteLine();
            }
            catch (Exception ex) // Catch
            {
                Console.WriteLine();
            }
        }
    }
}

public class Order
{
    public decimal Amount { get; set; }
    public List<Item> Items { get; set; }
}

public class User
{
    public bool IsPremium { get; set; }
}

public class Item
{
    public bool IsValid { get; set; }
}