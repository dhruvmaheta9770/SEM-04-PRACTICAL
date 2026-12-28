using System;
class VowelsConsonants
{
    static void Main()
    {
        string str;
        int vowels = 0, consonants = 0;

        Console.Write("Enter a string: ");
        str = Console.ReadLine();

        foreach (char ch in str.ToLower())
        {
            if (ch >= 'a' && ch <= 'z')
            {
                if (ch == 'a' || ch == 'e' || ch == 'i' ||
                    ch == 'o' || ch == 'u')
                {
                    vowels++;
                }
                else
                {
                    consonants++;
                }
            }
        }

        Console.WriteLine("Vowels = " + vowels);
        Console.WriteLine("Consonants = " + consonants);
    }
}


