using System;
class SwapNumbers
{
    static void Main(string[] args)
    {
        int a = 10, b = 20;

        Console.WriteLine("Before Swapping:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        a = a + b;
        b = a - b;
        a = a - b;

        Console.WriteLine("After Swapping:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
    }
}