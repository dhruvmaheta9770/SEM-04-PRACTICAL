using System;
class ArithmeticOperations
{
    static void Main(string[] args)
    {
        int a = 20, b = 10;

        int sum = a + b;
        int difference = a - b;
        int product = a * b;
        int quotient = a / b;

        Console.WriteLine("First Number = " + a);
        Console.WriteLine("Second Number = " + b);

        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Difference = " + difference);
        Console.WriteLine("Product = " + product);
        Console.WriteLine("Quotient = " + quotient);
    }
}
