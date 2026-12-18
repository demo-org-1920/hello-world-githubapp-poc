using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        Console.WriteLine("Removing even numbers...");
        numbers.RemoveAll(n => n % 2 == 0); // removes in place without enumerating the list at the same time
        Console.WriteLine("Done: " + string.Join(", ", numbers));
    }
}
