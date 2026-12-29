using System;
class SeriesA
{
    static void Main(string[] args)
    {
        int n;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            Console.Write(i + " ");
        }
    }
}


