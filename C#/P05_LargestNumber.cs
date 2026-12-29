using System;
class LargestNumber
{
    static void Main(string[] args)
    {
        int a = 10, b = 25, c = 15;

        if (a > b)
        {
            if (a > c)
            {
                Console.WriteLine("A is Largest");
            }
            else
            {
                Console.WriteLine("C is Largest");
            }
        }
        else
        {
            if (b > c)
            {
                Console.WriteLine("B is Largest");
            }
            else
            {
                Console.WriteLine("C is Largest");
            }
        }
    }
}
