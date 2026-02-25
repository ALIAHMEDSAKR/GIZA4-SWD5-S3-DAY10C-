using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day10
{

    //What are the benefits of using a generic sorting algorithm over a non-generic one? 
    /*
     Type Safety: Detect type errors at compile-time instead of runtime.
     Code Reusability: Write a single class or method that works with multiple data types.
     Performance: Avoids boxing/unboxing in value types, improving execution speed.
     */

    static class GenericsImplementation
    {
        public delegate bool ComparisonFunc<T>(T X, T Y);

        public static void SortingAlgorithm<T>(T[] values, ComparisonFunc<T> comparison)
        {
            int n = values.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (comparison(values[j], values[j + 1]))
                    {
                        Swap(ref values[j], ref values[j + 1]);
                    }
                }
            }
        }

        public static void Swap<T>(ref T a, ref T b)
        {
            //  Why is the use of generic methods beneficial when creating utility functions like Swap? 
            /*
             Utility functions are small, helpful methods that you use all over your application (like swapping items, calculating minimum/maximums, or printing logs). Making them generic provides three massive benefits:

                1. Universal Reusability (Write Once, Swap Anything)
                Imagine building a video game. You might need to swap the positions of two Player objects, swap two Weapon objects in an inventory, or swap two int scores on a leaderboard.

                If Swap wasn't generic, you would have to write SwapPlayers(), SwapWeapons(), and SwapInts(). By making it Swap<T>, you write the logic exactly once and it handles every data type in your entire application.

                2. Guaranteed Type Safety
                When you declare Swap<T>(ref T a, ref T b), you are forcing both variables to be the exact same type.

                If you try to run Swap<int>(ref myInt, ref myString), the C# compiler will immediately throw a red error and stop you.

                If you used the old, non-generic approach (ref object a, ref object b), C# would let you accidentally swap an integer with a string, which would completely crash your program later on. Generics protect you from yourself.

                3. Independence from the Class
                By making the method generic instead of the class, you don't have to create an instance of the class just to use it.

                Bad (Generic Class): You have to do new SortingAlgorithm<int>().Swap(...)

                Good (Generic Method): You just call SortingAlgorithm.Swap<int>(...) directly from anywhere in your code. It makes your utility functions act like standalone tools in a toolbox.
             */
            T temp = a;
            a = b;
            b = temp;
        }


        public static void Demo()
        {
            Employee[] employees =
          {
            new Employee { Name = "Alice", Salary = 75000m },
            new Employee { Name = "Bob", Salary = 50000m },
            new Employee { Name = "Charlie", Salary = 90000m }
            };



            ComparisonFunc<Employee> comparisonFunc;
            comparisonFunc = (e1, e2) => e1.Salary > e2.Salary;

            Console.WriteLine("Test Sorting Algo");
            SortingAlgorithm(employees, comparisonFunc);

            Console.WriteLine("Employees sorted by salary:");
            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.Name}: {employee.Salary:C}");
            }
        }


        public static void SortingAlgorithm2<T>(T[] values, Func<T, T, bool> comparison)
        {
            int n = values.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (comparison(values[j], values[j + 1]))
                    {
                        Swap(ref values[j], ref values[j + 1]);
                    }
                }
            }
        }

        public static void Demo2() {
            Employee[] employees =
            {
            new Employee { Name = "Alexander", Salary = 60000m },
            new Employee { Name = "Bob", Salary = 50000m },
            new Employee { Name = "Charlie", Salary = 90000m }
             };
            /*
             What is the advantage of using built-in delegates like Func?
            Eliminates Boilerplate Code: You never have to type public delegate ... at the top of your files ever again. 
            C# already wrote it for you.

            Universal Language for Developers: If another developer looks at your code and sees ComparisonFunc,
            they have to search your files to figure out what that means. If they see Func<int, int, bool>, 
            they instantly know exactly what it takes in and what it spits out without having to look anything up.

            Compatibility with LINQ: C#'s most powerful data-querying tool, LINQ (Language Integrated Query),
            is built entirely on Func and Action delegates. By using Func, your code naturally plays nicely with the rest of the C# ecosystem.
             */

            Func<Employee, Employee, bool> compareNameLength = (e1, e2) => e1.Name.Length > e2.Name.Length;

            SortingAlgorithm2(employees, compareNameLength);

            Console.WriteLine("Employees sorted by Name Length:");
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.Name} (Length: {emp.Name.Length})");
            }
        }


        public static void Demo3()
        {
            int[] numbersForAnon = { 5, 1, 4, 2, 3 };
            int[] numbersForLambda = { 5, 1, 4, 2, 3 };

            Func<int, int, bool> ascendingLogicAnon = delegate (int x, int y)
            {
                return x > y;
            };
            Func<int, int, bool> ascendingLogicLmd = (x, y) => x > y;

            //How do they differ in terms of readability and efficiency?
            //Feature       Anonymous Functions(delegate (int x) { ... })   Lambda Expressions(x => ...)
            //Readability   Poor. Highly cluttered. Requires typing the word delegate, explicit data types, curly braces {}, and the return keyword.Excellent.Clean and concise.Automatically guesses the data types(Type Inference) and removes the need for {} and return on single lines.
            //Efficiency	Same as Lambda.	Same as Anonymous Function.
            //Usage	Mostly obsolete. Only used in legacy code bases from before 2007.	The modern industry standard.
        }
    }
}
