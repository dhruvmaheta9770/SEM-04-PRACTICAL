using System;
class PrimeNumbers
{
    static void Main()
    {
        int i, j, count;

        Console.WriteLine("Prime numbers between 1 and 100:");

        for (i = 2; i <= 100; i++)
        {
            count = 0;

            for (j = 1; j <= i; j++)
            {
                if (i % j == 0)
                {
                    count++;
                }
            }

            if (count == 2)
            {
                Console.Write(i + " ");
            }
        }
    }
}

