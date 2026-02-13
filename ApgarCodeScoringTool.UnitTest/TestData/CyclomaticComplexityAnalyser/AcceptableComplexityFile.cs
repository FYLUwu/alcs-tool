public class MixedClass
{
    public void SimpleMethod(int x)
    {
        if (x > 0) // Complexity = 2
            Console.WriteLine(x);
    }

    public void ModerateMethod(Order order)
    {
        if (order == null) // +1
            return;

        if (order.Items.Count > 0) // +1
            foreach (var item in order.Items) // +1
                if (item.IsValid) // +1
                    Console.WriteLine();
                else // +1
                    Console.WriteLine();

        if (true == true) // +1
            Console.WriteLine();
        else if (true == true) // +1
            Console.WriteLine();
        // Complexity = 8
    }

    public void AnotherModerate(User user)
    {
        if (true) // +1
            if (user.IsPremium) // +1
                if (true) // +1
                    Console.WriteLine();

        try
        {
            Console.WriteLine();
        }
        catch (Exception ex) // +1
        {
            Console.WriteLine();
        }
        // Complexity = 5
    }
}