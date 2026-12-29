usign System;
class SeriesD
{
    static void Main(string[] args)
    {
        int n;

        Console.Write("Enter value of n: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i += 3)
        {
            Console.Write(i);

            if (i + 3 <= n)
                Console.Write(" + ");
        }
    }
}
