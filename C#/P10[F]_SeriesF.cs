using System;
class SeriesF
{
    static void Main(string[] args)
    {
        int n, a = 1, b = 2, c;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        while (a <= n)
        {
            Console.Write(a + " ");

            c = a * b;
            a = b;
            b = c;
        }
    }
}