using System;
using System.Collections.Generic;

class ListProcessor 
{
    public static void RemoveEvens(List<int> numbers) 
    {
        foreach (int num in numbers) 
        {
            if (num % 2 == 0) 
            {
                numbers.Remove(num);
            }
        }
    }
}
