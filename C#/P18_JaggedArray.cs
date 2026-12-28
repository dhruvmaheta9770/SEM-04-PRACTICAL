using System;
class JaggedArray
{
    static void Main()
    {
        int[][] arr = new int[3][];

        arr[0] = new int[2];
        arr[1] = new int[3];
        arr[2] = new int[4];

        Console.WriteLine("Enter array elements:");

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                arr[i][j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("Jagged array elements are:");

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + "\t");
            }
            Console.WriteLine();
        }
    }
}


