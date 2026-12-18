using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        // Bug 1: foreach + Remove -> throws InvalidOperationException
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        Console.WriteLine("Removing even numbers with foreach...");
        foreach (var n in numbers)
        {
            if (n % 2 == 0)
            {
                numbers.Remove(n); // modifies the collection while it is being enumerated
            }
        }
        Console.WriteLine("Done: " + string.Join(", ", numbers)); // never reached
    }
}
