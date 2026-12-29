using System;
class DayOfWeek
{
    static void Main(string[] args)
    {
        int day;

        Console.WriteLine("Days of the Week:");
        Console.WriteLine("1. Monday");
        Console.WriteLine("2. Tuesday");
        Console.WriteLine("3. Wednesday");
        Console.WriteLine("4. Thursday");
        Console.WriteLine("5. Friday");
        Console.WriteLine("6. Saturday");
        Console.WriteLine("7. Sunday");

        Console.Write("\nEnter day number (1-7): ");
        day = Convert.ToInt32(Console.ReadLine());

        switch (day)
        {
            case 1:
                Console.WriteLine("Selected Day: Monday");
                break;

            case 2:
                Console.WriteLine("Selected Day: Tuesday");
                break;

            case 3:
                Console.WriteLine("Selected Day: Wednesday");
                break;

            case 4:
                Console.WriteLine("Selected Day: Thursday");
                break;

            case 5:
                Console.WriteLine("Selected Day: Friday");
                break;

            case 6:
                Console.WriteLine("Selected Day: Saturday");
                break;

            case 7:
                Console.WriteLine("Selected Day: Sunday");
                break;

            default:
                Console.WriteLine("Invalid Day Number!");
                break;
        }
    }
}
