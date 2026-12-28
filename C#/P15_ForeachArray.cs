using System;
class ForeachArray
{
    static void Main()
    {
        string[] names = { "Dhruv", "Rahul", "Amit", "Raj" };

        Console.WriteLine("Names are:");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }
}


