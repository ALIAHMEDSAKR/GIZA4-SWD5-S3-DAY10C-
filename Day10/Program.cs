using System;

namespace Day10
{
    internal class Program
    {
        //public static int CompareFunc(Employee e1 , Employee e2)
        //{
        //if (e1.Salary > e2.Salary)
        //return 1;
        //else if (e1.Salary < e2.Salary)
        //return -1;
        //else
        //return 0;
        //}

        static void Main(string[] args)
        {
            //SortingTwo<string>.Demo();

            //Manager.ManagerDemo();
            //Demo4();
            //StringTransformations.StringTrDemo();
            //MathEngine.MathDemo();
            //DataTransformer.TransformationDemo();

        }

        public static T? GetDefault<T>()
        {
            return default;
        }

        public static void Demo4() {


            /*
             1. Why it is Crucial (The "Null" Problem)
            Imagine you are writing a generic method to find an item in an array. If the item isn't there, you want to return "nothing".

            Before you knew about default(T), you might try to write this:

           
            public T FindItem<T>(T[] array)
            {
                ... search logic ...
                return null; // ERROR! 
            }
            C# will immediately throw a red squiggly error at return null;.
            Why? Because the compiler says, "Wait a minute. What if T is an integer? An integer cannot be null!"
            You cannot assign null to an int, and you cannot assign 0 to an Employee. Because T could be anything,
            you need a universal keyword that says, "Give me the empty state for whatever this is." That is exactly what default(T) does.

            2. How it Handles Value vs. Reference Types
                To understand how default(T) decides what to return, you have to look at how C# stores data in your computer's memory.

                Value Types (e.g., int, bool, double, structs): These hold their actual data directly in memory (on the Stack). They physically cannot be null because the memory space always exists. Therefore, default(T) completely zeroes them out.

                int becomes 0.

                bool becomes false.

                double becomes 0.0.

                Reference Types (e.g., string, Employee, arrays, classes):
                These do not hold their actual data directly. Instead, they hold a pointer (a reference) to somewhere else in memory (the Heap) where the data actually lives. Therefore, default(T) wipes out the pointer.

                It becomes null (meaning "I am pointing at absolutely nothing right now").

                Summary: default(T) acts as a safe, universal reset button. It gives you 0 (or false) for numbers and logic, and null for objects, preventing your generic code from crashing when it encounters different data types.
             */
            Console.WriteLine("--- Value Types ---");

            int myInt = GetDefault<int>();
            Console.WriteLine($"Default int: {myInt}"); // Prints 0

            bool myBool = GetDefault<bool>();
            Console.WriteLine($"Default bool: {myBool}"); // Prints False

            Console.WriteLine("\n--- Reference Types ---");

            string myString =  GetDefault<string>();
            Console.WriteLine($"Default string is null? {myString == null}"); // Prints True

            Employee myEmployee = GetDefault<Employee>();
            Console.WriteLine($"Default Employee is null? {myEmployee == null}"); // Prints True
        }
    }
}
