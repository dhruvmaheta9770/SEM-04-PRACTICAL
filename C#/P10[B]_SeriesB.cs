using System;
class SeriesB
{
    static void Main(string[] args)
    {
        int n;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i += 2)
        {
            Console.Write(i + " ");
        }
    }
}


