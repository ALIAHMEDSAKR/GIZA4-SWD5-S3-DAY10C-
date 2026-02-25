namespace Day10
{
    /*
     * How do lambda expressions improve the readability and flexibility of sorting methods? 
     1. Readability: Removing the Clutter
     2. Flexibility: Changing Rules on the Fly
     */
    public class SortingTwo
    {
        //public delegate bool ComparisonFunc(T X, T Y);

        //public static void Sort(T[] values, ComparisonFunc comparison)
        //{
        //int n = values.Length;
        //for (int i = 0; i < n - 1; i++)
        //{
        //for (int j = 0; j < n - i - 1; j++)
        //{
        //if (comparison(values[j], values[j + 1]))
        //{
        //Swap(ref values[j], ref values[j + 1]);
        //}
        //}
        //}
        //}
        public static void Sort<T>(T[] values) where T : IComparable<T> , ICloneable
        {
            int n = values.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (values[j].CompareTo(values[j + 1]) == 1)
                    {
                        Swap(ref values[j], ref values[j + 1]);
                    }
                }
            }
        }

        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }


        public static void Demo()
        {
            //int[] numbers = { 15, 3, 99, 42, 7 };


            ////SortingTwo<int>.ComparisonFunc descendingLogic = (x, y) => x < y;

            ////Console.WriteLine("Original Array: " + string.Join(", ", numbers));

            ////SortingTwo<int>.Sort(numbers, descendingLogic);

            ////Console.WriteLine("Descending Array: " + string.Join(", ", numbers));

            //SortingTwo<string>.ComparisonFunc alphFunc = (x , y) => x.Length > y.Length;
            //string[] words = { "apple", "banana", "fig", "grapefruit", "kiwi" };
            //Console.WriteLine("Original Array: " + string.Join(", ", words));
            //SortingTwo<string>.Sort(words, alphFunc);
            //Console.WriteLine("Sorted by Length: " + string.Join(", ", words));
        }


        public static void Demo5()
        {
            Manager[] originalArray =
            {
            new Manager { Name = "Alice", Salary = 75000m },
            new Manager { Name = "Bob", Salary = 50000m }
            };

            Manager[] clonedArray = new Manager[originalArray.Length];

            for (int i = 0; i < originalArray.Length; i++)
            {
                clonedArray[i] = (Manager)originalArray[i].Clone();
            }

            // Sort the cloned array
            Sort(clonedArray);

            Console.WriteLine($"Original first person: {originalArray[0].Name} ({originalArray[0].Salary:C})");
            Console.WriteLine($"Cloned & Sorted first person: {clonedArray[0].Name} ({clonedArray[0].Salary:C})");
        }
    }
}

