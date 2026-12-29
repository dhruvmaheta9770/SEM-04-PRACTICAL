using System;
class PositiveNegative
{
    static void Main(string[] args)
    {
        int num = -5;

        if (num > 0)
        {
            Console.WriteLine("Number is Positive");
        }
        else if (num < 0)
        {
            Console.WriteLine("Number is Negative");
        }
        else
        {
            Console.WriteLine("Number is Zero");
        }
    }
}
