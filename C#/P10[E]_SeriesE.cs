using System;
class SeriesE
{
    static void Main(string[] args)
    {
        int n, a = 0, b = 1, c;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        while (a <= n)
        {
            Console.Write(a + " ");

            c = a + b;
            a = b;
            b = c;
        }
    }
}
