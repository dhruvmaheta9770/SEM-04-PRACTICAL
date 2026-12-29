using System;
class AcceptNumbers
{
    static void Main(string[] args)
    {
        int num;

        do
        {
            Console.Write("Enter a number (0 to stop): ");
            num = Convert.ToInt32(Console.ReadLine());

        } while (num != 0);

        Console.WriteLine("Zero entered. Program stopped.");
    }
}

