using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        // Bug 1: foreach + Remove -> throws InvalidOperationException
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        Console.WriteLine("Removing even numbers with foreach...");
        numbers.RemoveAll(n => n % 2 == 0); // removes in place without enumerating
        Console.WriteLine("Done: " + string.Join(", ", numbers));
    }
}
