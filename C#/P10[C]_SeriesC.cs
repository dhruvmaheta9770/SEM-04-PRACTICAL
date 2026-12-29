using System;
class SeriesC
{
    static void Main(string[] args)
    {
        int n, sum = 0;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 2; i <= n; i += 2)
        {
            Console.Write(i);

            sum = sum + i;

            if (i + 2 <= n)
                Console.Write(" + ");
        }

        Console.WriteLine(" = " + sum);
    }
}


