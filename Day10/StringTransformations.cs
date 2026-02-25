using System.Threading.Channels;

namespace Day10
{

    //What are the benefits of using delegates for string transformations in a functional programming style?
    /*
        Flexibility & Runtime Selection
        Composability & Chaining
        Separation of Concerns
        Code Reusability
        Functional Style Benefits
        Functions as values: You treat methods as objects you can pass around, store, and combine
        Higher-order functions: Methods that accept/return delegates enable powerful abstractions
        Immutability-friendly: Each chain creates a new delegate; original ones remain unchanged
     */

    public delegate void StringTransform(string input);
    class StringTransformations
    {

        public static void ToUpperCase(string input)
        {
            Console.WriteLine(input.ToUpper());
        }
        public static void ToLowerCase(string input)
        {
            Console.WriteLine(input.ToLower());
        }
        public static void ReverseString(string input)
        {
            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            Console.WriteLine(new string(charArray));
        }



        public static void StringTrDemo()
        {
            Console.WriteLine("Enter Input");
            string? input = Console.ReadLine();

            StringTransform typeATransform;
            typeATransform = ToUpperCase;
            StringTransform typeBTransform;
            typeBTransform = typeATransform + ToLowerCase;
            StringTransform typeCTransform;
            typeCTransform = typeBTransform + ReverseString;

            Console.WriteLine("Select Option \n 1-ToUpper \n 2-ToUpper + ToLower \n 3-ToUpper + ToLower + Reverse");
            string? ch = Console.ReadLine();

            switch(ch)
            {
                case "1":
                    typeATransform(input);
                    break;
                case "2":
                    typeBTransform(input);
                    break;
                case "3":
                    typeCTransform(input);
                    break;
                default:
                    throw new ArgumentException("Invalid Selection");

            }

        }

    }
}
