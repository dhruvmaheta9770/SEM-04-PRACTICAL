using System;
class ReverseString
{
    static void Main()
    {
        string str, rev = "";

        Console.Write("Enter a string: ");
        str = Console.ReadLine();

        for (int i = str.Length - 1; i >= 0; i--)
        {
            rev = rev + str[i];
        }

        Console.WriteLine("Reverse string = " + rev);
    }
}


