using System;

namespace Assignment8
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] arr1 = new int[3, 3];
            int[,] arr2 = new int[3, 3];
            
            // print array function
            static void PrintArray(int[,] array)
            {
                for (int r = 0; r < array.GetLength(0); r++)
                {
                    for (int c = 0; c < array.GetLength(1); c++)
                    {
                        Console.Write(array[r, c] + "   ");

                    }
                    Console.WriteLine();
                }
            }

          
            
            //compare array
            static void compareArrays(int[,] Array1,int[,] Array2)
            {
                if (Array.Equals(Array1, Array2) == true)
                {
                    Console.WriteLine("Arrays are equivalent.");
                }
                else Console.WriteLine("Arrays are not equivalent.");
            }


            //array 1 setup

            for (int r = 0; r < arr1.GetLength(0); r++)
            {
                for (int c = 0; c< arr1.GetLength(1); c++)
                {
                    Console.Write("Array 1 slot " + (r,c) + ":");
                    arr1[r, c] = Convert.ToInt32(Console.ReadLine());
                }
            }
            PrintArray(arr1);
            //array 2 setup

            for (int r = 0; r < arr2.GetLength(0); r++)
            {
                for (int c = 0; c < arr2.GetLength(1); c++)
                {
                    Console.Write("Array 2 slot " + (r,c) + ":");
                    arr2[r, c] = Convert.ToInt32(Console.ReadLine());
                }
            }
            PrintArray(arr2);

            compareArrays(arr1,arr2);

        }
    }
}
