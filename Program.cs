using System;

namespace DeveloperTest
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------- Task 1 ----------
            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;

            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Is Admin: " + isAdmin);
            Console.WriteLine();

            // ---------- Task 2 ----------
            Console.Write("Enter an integer: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
                Console.WriteLine("Even");
            else
                Console.WriteLine("Odd");
            Console.WriteLine();

            // ---------- Task 3 ----------
            Console.WriteLine("Numbers from 1 to 10:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // ---------- Task 4 ----------
            int[] numbers = { 2, 4, 6, 8, 10 };
            int sum = 0;

            Console.WriteLine("Array elements:");
            foreach (int n in numbers)
            {
                Console.WriteLine(n);
                sum += n;
            }

            Console.WriteLine("Sum of all elements: " + sum);
            Console.WriteLine();

            // ---------- Task 5 ----------
            Greet("Alice");
        }

        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}
