using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {




            {
                // =========================
                // Question 1
                // =========================
                string[] fruits = { "Apple", "Banana", "Orange", "Mango", "Grapes", "Kiwi" };

                Console.WriteLine("Question 1:");
                for (int i = 0; i < fruits.Length; i++)
                {
                    Console.WriteLine("fruit at index " + i + ":" + fruits[i]);
                }

                Console.WriteLine("Total Fruits = " + fruits.Length);

                // =========================
                // Question 2
                // =========================
                Console.WriteLine("\nQuestion 2:");

                int[] numbers = new int[5];
                Console.WriteLine("input 5 numbers into the array");

                for (int i = 0; i < 5; i++)
                {
                    Console.Write("number at index "  + i+":");
                    numbers[i] = int.Parse(Console.ReadLine());
                }

                Console.Write("Original: ");
                foreach (int n in numbers)
                {
                    Console.Write(n + " ");
                }

                Array.Reverse(numbers);

                Console.Write("\nReversed: ");
                foreach (int n in numbers)
                {
                    Console.Write(n + " ");
                }

                // =========================
                // Question 3
                // =========================
                Console.WriteLine("\n\nQuestion 3:");

                string[] colors = { "Red", "Blue", "Rose", "Green", "ruby" };

                int count = 0;

                Console.Write("Color starting with 'R': ");

                foreach (string c in colors)
                {
                    if (c.ToLower().StartsWith("r"))
                    {
                        Console.Write(c + " ");
                        count++;
                    }
                }

                Console.WriteLine("\nTotal colors starting with 'R': " + count);

                // =========================
                // Question 4
                // =========================
                Console.WriteLine("\nQuestion 4:");



                int[] arr = new int[6];
                int sum = 0;

                Console.WriteLine("Input 6 numbers into the array:");

                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write("Number at index " + i + ": ");
                    arr[i] = Convert.ToInt32(Console.ReadLine());
                    sum += arr[i];
                }

                Console.WriteLine();

                Console.WriteLine("Sum of elements: " + sum);
                Console.WriteLine("Average of elements: " + (double)sum / arr.Length);

                Array.Sort(arr);

                Console.WriteLine("Min : " + arr[0]);
                Console.WriteLine("Max : " + arr[arr.Length - 1]);

                Console.Write("Sort : ");

                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i]);

                    if (i < arr.Length - 1)
                        Console.Write(",");
                }
            }
        }
    }
}
