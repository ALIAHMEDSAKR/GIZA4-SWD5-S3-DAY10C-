namespace Day10
{
    public class DelegateMastery
    {

        /*
         1. What role do predicates play in functional programming, and how do they enhance code clarity?Predicates are specialized functions that always return a boolean (true or false). 
        In functional programming, they act as the primary routing and filtering mechanism. 
        They enhance clarity by reading like standard English sentences. Passing isEven to a filter method makes the code's intent instantly obvious without requiring the reader to parse the underlying math or logic.
        2. How do anonymous functions improve code modularity and customization?They allow you to pass custom behavior directly into a method at the exact moment it's called. 
        Instead of writing a dozen hard-coded methods (e.g., FilterByA, FilterByB, FilterByLength),
        you write one generic filter method and inject the specific condition on the fly.
        .This keeps your class clean and your namespace free of single-use methods.
        3. When should you prefer anonymous functions over named methods in implementing mathematical operations?
        You should prefer anonymous functions when the mathematical operation is highly specific to the current context, simple, and won't be reused elsewhere in your application.
        If it's a core business logic formula (like calculating a complex tax rate), use a named method.
        If it's a one-off transformation for a specific UI display, an anonymous function is perfect.
        4. What makes lambda expressions an essential feature in modern C# programming?Lambda expressions are the backbone of LINQ (Language Integrated Query).
        Without the ultra-concise => syntax, writing declarative data manipulations would be incredibly verbose and tedious.
        Lambdas strip away all the boilerplate of the older delegate(...) syntax, leaving only the essential logic.
        5. How do lambda expressions enhance the expressiveness of mathematical computations in C#?Lambdas map very closely to standard mathematical notation.
        Writing (x, y) => x / y mirrors how you would write a function on paper ($f(x,y) = x/y$).
        This visual conciseness makes mathematical transformations in code highly readable and declarative,
        eliminating the noise of types, return statements, and curly braces.
         */
        public static List<int> FilterIntegers(List<int> numbers, Predicate<int> condition)
        {
            return numbers.FindAll(condition);
        }

        public static List<string> FilterStrings(List<string> items, Func<string, bool> condition)
        {
            return items.Where(condition).ToList();
        }

        public static int CalculateInts(int a, int b, Func<int, int, int> operation)
        {
            return operation(a, b);
        }

        public static double CalculateDoubles(double a, double b, Func<double, double, double> operation)
        {
            return operation(a, b);
        }

        public static void Main()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Predicate<int> isEven = x => x % 2 == 0;
            List<int> evenNumbers = FilterIntegers(numbers, isEven);

            List<string> words = new List<string> { "apple", "banana", "apricot", "cherry", "cat" };

            var startsWithA = FilterStrings(words, delegate (string s) { return s.StartsWith("a"); });
            var containsAn = FilterStrings(words, delegate (string s) { return s.Contains("an"); });

            int sum = CalculateInts(10, 5, delegate (int x, int y) { return x + y; });
            int difference = CalculateInts(10, 5, delegate (int x, int y) { return x - y; });
            int product = CalculateInts(10, 5, delegate (int x, int y) { return x * y; });

            var lengthGreaterThanThree = FilterStrings(words, w => w.Length > 3);
            var containsLetterE = FilterStrings(words, w => w.Contains("e"));

            double division = CalculateDoubles(15.0, 3.0, (x, y) => x / y);
            double exponentiation = CalculateDoubles(2.0, 3.0, (x, y) => Math.Pow(x, y));

            Console.WriteLine($"Evens: {string.Join(", ", evenNumbers)}");
            Console.WriteLine($"Starts with A: {string.Join(", ", startsWithA)}");
            Console.WriteLine($"Contains 'an': {string.Join(", ", containsAn)}");
            Console.WriteLine($"Sum: {sum}, Difference: {difference}, Product: {product}");
            Console.WriteLine($"Length > 3: {string.Join(", ", lengthGreaterThanThree)}");
            Console.WriteLine($"Contains 'e': {string.Join(", ", containsLetterE)}");
            Console.WriteLine($"Division: {division}, Exponentiation: {exponentiation}");
        }
    }

    public class ActionExample
    {
        // Function that takes a list and an Action delegate

        /*
         Why Action is Preferred for Void Returns
Action is the standard choice for operations that do not return a value for a few key reasons:

Clear Intent: Using Action immediately signals to any developer reading the code that the method is executed purely for its side effects (like logging, updating a UI, or writing to a file), not to compute and return data.

Prevents Misuse: Because Action cannot return a value, the compiler enforces that developers do not accidentally try to assign its result to a variable.

Standardization: Just like Func, Action removes the need to write custom void delegates (e.g., public delegate void PrintDelegate(string msg);). It unifies how void callbacks are handled across the .NET ecosystem.
         */
        public static void ApplyAction(List<string> items, Action<string> action)
        {
            foreach (string item in items)
            {
                action(item);
            }
        }

        public static void Main()
        {

            Action<string> printToConsole = message => Console.WriteLine(message);


            List<string> words = new List<string> { "Apple", "Banana", "Cherry" };


            ApplyAction(words, printToConsole);


        }
        class DataTransformer
        {
            public delegate R Transformer<T, R>(T value);



            public static List<R> TransformList<T, R>(List<T> values, Transformer<T, R> transformer)
            {

                var list = new List<R>();

                foreach (var value in values)
                {
                    list.Add(transformer(value));
                }

                return list;

            }

            /*
             What are the advantages of using generic delegates in transforming data structures?
            The "Map" Pattern: You just created a universal "Map" function. This is a foundational concept in programming where you take an array of shape A, map it to a new shape B, and output an array of shape B. Because you used generics (T and R), you only have to write the looping logic once for your entire application.

                Type Safety During Transformation: Because C# checks the types <T, R> at compile-time, it is impossible to accidentally return the wrong data type. If your delegate promises to return a string, but your lambda tries to return an int, the code simply will not build. It completely eliminates runtime casting errors.

                Decoupling Data from Logic: The list doesn't care how it is being transformed, and the transformation logic doesn't care how the list is being iterated. They are completely separated, which makes your code highly readable and incredibly easy to test.
             */

            public static void TransformationDemo()
            {
                List<int> numbers = new List<int> { 100, 200, 300 };

                Transformer<int, string> intToStringRule = (num) => "Number is: " + num.ToString();

                List<string> stringList = DataTransformer.TransformList(numbers, intToStringRule);

                Console.WriteLine("Original List type: " + numbers.GetType());
                Console.WriteLine("Transformed List type: " + stringList.GetType());



                foreach (string str in stringList)
                {
                    Console.WriteLine(str);
                }
            }


            public static void SquareRT()
            {
                Func<int, int> square = x => x * x; ;

                List<int> myNumbers = new List<int> { 1, 2, 3, 4, 5 };

                List<int> squaredNumbers = ApplySquare(myNumbers, square);

                Console.WriteLine("Squared numbers: " + string.Join(", ", squaredNumbers));
            }

            public static List<int> ApplySquare(List<int> numbers, Func<int, int> operation)
            {
                var srtList = new List<int>();
                foreach (var item in numbers)
                {
                    srtList.Add((int)Math.Sqrt(Convert.ToDouble(item)));
                }
                return srtList;
            }
        }

        /*
         How Func Simplifies Delegates
    Func significantly streamlines C# development in several ways:

    Eliminates Custom Boilerplate: Before generic delegates, you had to explicitly declare custom delegate types for every unique signature (e.g., public delegate int SquareDelegate(int x);). Func provides a built-in generic alternative.

    Improves Code Readability: When you see Func<int, string, bool>, you instantly know the method takes an int and a string, and returns a bool. The last type parameter is always the return type.

    Enhances Interoperability: Because Func is built into the .NET framework, it acts as a standard language across different libraries and APIs, particularly with LINQ (Language Integrated Query).
         */
    }
}
