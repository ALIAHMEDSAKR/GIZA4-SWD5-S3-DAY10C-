namespace Day10
{
    public class MathEngine
    {
        public delegate int MathOperation(int a, int b);

        public static int ExecuteOperation(int x, int y, MathOperation operation)
        {
            return operation(x, y);
        }

        public static void MathDemo()
        {
            int a = 20;
            int b = 5;

            int sum = ExecuteOperation(a, b, (x, y) => x + y);
            int difference = ExecuteOperation(a, b, (x, y) => x - y);
            int product = ExecuteOperation(a, b, (x, y) => x * y);
            int division = ExecuteOperation(a, b, (x, y) => x / y);

            Console.WriteLine($"Number 1 = {a} | Number 2 = {b}");
            Console.WriteLine($"Sum = {sum}");
            Console.WriteLine($"Difference = {difference}");
            Console.WriteLine($"Product = {product}");
            Console.WriteLine($"division = {division}");
            /*
             How do delegates promote code reusability and flexibility in mathematical operations?
            Total Reusability: Look at the ExecuteOperation method. It is written exactly one time. If we didn't use delegates, 
            we would have been forced to write a separate method for Add(a, b), Subtract(a, b),
            Multiply(a, b), etc. The delegate condenses endless possible methods into a single execution engine.

            Ultimate Flexibility (Open/Closed Principle): Imagine you compile your MathEngine class into a library and give it to another developer.
            Tomorrow, they decide they want to calculate the Modulus (remainder) of two numbers.
            They do not need access to your source code to change your engine. They just pass in their own rule: MathEngine.ExecuteOperation(10, 3, (x, y) => x % y);. 
            Your engine is closed for modification, but infinitely open for extension.
             */
        }
    }
}
