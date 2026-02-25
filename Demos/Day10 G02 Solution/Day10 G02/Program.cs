using System;
using System.Collections;

namespace Day10_G02
{
    #region Employee
    class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }

        public Employee(int _id, string _name, double _salary)
        {
            Id = _id;
            Name = _name;
            Salary = _salary;
        }

        public override string ToString()
        {
            return $"Id is {Id}, Name is {Name}, Salary is {Salary}";
        }



        ////// before 2005 >> No Generics :
        //// Compare to what?
        //public int CompareTo(object obj)
        //{
        //    //// casting :
        //    Employee Passed = (Employee)obj;
        //    if (this.Salary > Passed.Salary)
        //        return 1;
        //    else if (this.Salary < Passed.Salary)
        //        return -1;
        //    else
        //        return 0;

        //    // Unsafe >>
        //    // May throw InvalidCastException 
        //    // rec approaches ?

        //    // self
        //    // 1- IS Conditional operator
        //    // if(obj is Employee Passed) { // process }
        //    // 2- as cast operator
        //    // Employee Passed = obj as Employee;

        //    // Violation type Safety >> object
        //}


        //after 2005 : 
        //Generic Interface
        public int CompareTo(Employee other)
        {
            // No casting
            // Type safety
            //if (this.Salary > other.Salary)
            //    return 1;
            //else if (this.Salary < other.Salary)
            //    return -1;
            //else
            //    return 0;

            return this.Salary.CompareTo(other.Salary);
        }
    }
    #endregion

    #region Part01
    static class SortingAlgorithm<T> where T : IComparable<T>
        // T must be class or struct implementing IComparable<class/struct>
    {
        #region Sorting
        //{ 5, 3, 8, 4, 2 }
        // 1- i=0 : { 3, 5, 4, 2, 8 }
        // 1- i=1 : { 3, 4, 2, 5, 8 }
        // 1- i=2 : { 3, 2, 4, 5, 8 }
        // 1- i=3 : { 2, 3, 4, 5, 8 }

        #region Non Generic Sort
        //public static void Sort(int[] numbers)
        //{
        //    for (int i = 0; i < numbers.Length - 1; i++)
        //    {
        //        for (int j = 0; j < numbers.Length - 1 - i; j++)
        //        {
        //            if (numbers[j] > (numbers[j + 1]))
        //            {
        //                Swap(ref numbers[j], ref numbers[j + 1]);
        //            }
        //        }
        //    }
        //}

        //public static void Swap(ref int a, ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion

        // Design Generic Sort :
        // 1- > : not implemented in all data types
        // 2- ? : CompareTo : not implemented in all data types
        // 3- ? : T >> :
        // narrow scope
        // > :: invalid
        // compareTo :: T : IComparable ?

        // object == T
        // Constraint To T ? narrow scope

        #region Constraints
        // Constraints : 
        // T : Condition >> Scope Concise 
        /*
         1- Primary 0 : 1 : take at first
             1-1 : General
             class , struct
             C# 7.0 >> Enum >>> self

             T : class , struct

             1-2 : Special 
             T : Employee  >> Employee or any inherit from employee
             >> not to be sealed 

         2- Secondary(Interface) >> 0 : M 
             Multiple interfaces
             Note the order

         3- Constructor >>> Self >> one use case 
         */
        #endregion

        #region Generic Sort
        ////// Dev 01

        ///// <summary>
        ///// Documentation
        ///// </summary>
        ///// <param name="items"></param>

        public static void Sort(T[] items)
        {
            for (int i = 0; i < items.Length - 1; i++)
            {
                for (int j = 0; j < items.Length - 1 - i; j++)
                {
                    if (items[j].CompareTo(items[j + 1]) == 1)
                    {
                        Swap(ref items[j], ref items[j + 1]);
                    }
                }
            }
        }

        public static void Swap(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        #endregion
    }
    #endregion



    //01
    //public delegate bool CompareFuncDelegate (int X, int Y);
    //02  Generic Delegate
    //public delegate bool CompareFuncDelegate<T>(T X, T Y);
    //03  Generic + General form
    //public delegate TResult CompareFuncDelegate<in T1,in T2,out TResult>(T1 X, T2 Y);

    // Gurantee>> Clean ?
    // Contraints >>
    // 1- in : Paremeter Type
    // 2- out : return 

    static class SortingTwo<T>
    {
        //{ 5, 3, 8, 4, 2 }
        // 1- i=0 : { 3, 5, 4, 2, 8 }
        // 1- i=1 : { 3, 4, 2, 5, 8 }
        // 1- i=2 : { 3, 2, 4, 5, 8 }
        // 1- i=3 : { 2, 3, 4, 5, 8 }

        #region static Design
        // 01 : static Design
        //public static void SortAsc(int[] numbers)
        //{
        //    for (int i = 0; i < numbers.Length - 1; i++)
        //    {
        //        for (int j = 0; j < numbers.Length - 1 - i; j++)
        //        {
        //            if (numbers[j] > (numbers[j + 1]))
        //            {
        //                Swap(ref numbers[j], ref numbers[j + 1]);
        //            }
        //        }
        //    }
        //}
        //public static void sortdesc(int[] numbers)
        //{
        //    for (int i = 0; i < numbers.Length - 1; i++)
        //    {
        //        for (int j = 0; j < numbers.Length - 1 - i; j++)
        //        {
        //            if (numbers[j] < (numbers[j + 1]))
        //            {
        //                Swap(ref numbers[j], ref numbers[j + 1]);
        //            }
        //        }
        //    }
        //}
        //public static void Swap(ref int a, ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion

        #region Dynamic Design
        // Dev 01
        // Design Dynamic Sort :
        // 1- function contain info ? Asc or Desc (info >> function)
        // 2- Function take another function as a parameter

        // Delegate : Parameterize function call
        // Js : Call back function >> Like him
        // Extensibilty Points >> Inject functionality 

        //public static void Sort(int[] numbers, CompareFuncDelegate compareFunc)
        //{
        //    for (int i = 0; i < numbers.Length - 1; i++)
        //    {
        //        for (int j = 0; j < numbers.Length - 1 - i; j++)
        //        {
        //            // if (numbers[j] > (numbers[j + 1])) >> static
        //            // if (CompareFunctions.CompareAsc(numbers[j],numbers[j + 1])) >> static
        //            if (compareFunc.Invoke(numbers[j],numbers[j + 1]))
        //            {
        //                Swap(ref numbers[j], ref numbers[j + 1]);
        //            }
        //        }
        //    }
        //}
        //public static void Swap(ref int a, ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion

        #region Generic Dynamic Design
        // Design Generic + Dynamic Sort ?
        // Dev 01
        public static void Sort(T[] items, Func<T, T, bool> compareFunc)
        {
            for (int i = 0; i < items.Length - 1; i++)
            {
                for (int j = 0; j < items.Length - 1 - i; j++)
                {
                    if (compareFunc.Invoke(items[j], items[j + 1]))
                    {
                        Swap(ref items[j], ref items[j + 1]);
                    }
                }
            }
        }
        public static void Swap(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
    }


    // .Net : Built_in delegates cover all what u want 
    // No Declare delgate
    // 1- Predicate : return > bool , Parameters : one Parameter
    // 2- Func : Return (Must) , Parameters :  0 : 16 >> 17 version
    // 3- Action : No return , Parameters :  0 : 16 
    static class StringFunctions
    {
        public static int GetCountOfUpper(string str)
        {
            int Count = 0;
            foreach (char c in str)
                if (char.IsUpper(c))
                    Count++;
            return Count;
            // approach code performance >> alternative approach >> self
        }
    }

    // step 0 : Declare delegate with same signature of  >  GetCountOfUpper
    public delegate int StringCountUpperFuncDelegate(string str);

    internal class Program
    {
        static void Main()
        {
            #region Sort
            ////// Dev02
            //// sort numbers
            //int[] Nums = { 1, 5, 3 };
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingAlgorithm<int>.Sort(Nums);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);

            //Employee E01 = new Employee();
            //Employee E02 = new Employee();
            //if (E01 > E02)
            //    Console.WriteLine("Greater");
            //else
            //    Console.WriteLine("No");

            //// Dev02
            //// sort Emps :
            ////Console.Clear();
            //Employee[] Emps =
            //{
            //    new Employee(1,"Ali",4567),
            //    new Employee(2,"Abdo",9567),
            //    new Employee(3,"Ismail",3567)
            //};
            //foreach (Employee item in Emps)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingAlgorithm<Employee>.Sort(Emps);
            //foreach (Employee item in Emps)
            //    Console.WriteLine(item);
            #endregion

            #region Delegates _ Level 01 - Syntax and Structure
            //// Js : 
            //// var X = function () {  } ;

            //// Delegates : 
            //// Point to function >> stratergy DP 
            //// C# lang feature 

            //// Point to fun through var ?
            //int X = StringFunctions.GetCountOfUpper;

            //// in Csharp > Point to function through variable ?
            //// Delegate have same signature of pointed function
            //// Delegate       Signature

            //// Delegate : special class (Internally class)

            // step 1 : Declare ref from this delegate 
            StringCountUpperFuncDelegate stringFunc;
            // step 2 : initialize this ref , var , (Point to function)
            stringFunc = new StringCountUpperFuncDelegate(StringFunctions.GetCountOfUpper);
            stringFunc = StringFunctions.GetCountOfUpper; // syntax sugar
            // step 3 : use ref  ,  call function (Propagation)
            stringFunc.Invoke("Abdo Shaaban");
            stringFunc("Abdo Shaaban");  // syntax sugar 


            int X = stringFunc("Abdo Shaaban"); // syntax sugar 
            //Console.WriteLine(X); //2

            #endregion

            #region Dynamic,Generic
            // 01 static
            //int[] Nums = { 1, 5, 3 };
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo.SortAsc(Nums);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo.sortdesc(Nums);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);

            // 02 dynamic
            //int[] Nums = { 1, 5, 3 };
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo.Sort(Nums, CompareFunctions.CompareAsc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo.Sort(Nums, CompareFunctions.CompareDesc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);


            ////03
            ////Console.Clear();
            //string[] Names = { "Ali", "Abdo", "Mahmoud", "Ahmed" };
            //foreach (string item in Names)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo<string>.Sort(Names , CompareFunctions.CompareLengthAsc );
            //foreach (string item in Names)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo<string>.Sort(Names, CompareFunctions.CompareLengthDesc);
            //foreach (string item in Names)
            //    Console.WriteLine(item);

            //Console.WriteLine();

            //int[] Nums = { 1, 5, 3 };
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo<int>.Sort(Nums, CompareFunctions.CompareAsc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //SortingTwo<int>.Sort(Nums, CompareFunctions.CompareDesc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            #endregion


            //Func<int, int, bool> comparefuncasc = CompareFunctions.CompareAsc;
            //SortingTwo<int>.Sort(Nums, comparefuncasc);
            ////sortingtwo.sort(nums,comparefunctions.compareasc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //Func<int, int, bool> comparefuncdesc = CompareFunctions.CompareDesc;
            //SortingTwo<int>.Sort(Nums, comparefuncdesc);
            ////sortingtwo.sort(nums, comparefunctions.comparedesc);
            //foreach (int item in Nums)
            //    Console.WriteLine(item);


            // Use function inside function (Parameterize):
            // var X = function () {  } ;

            //Anonymous function in C# ? 
            // Function >> functionality >> without any details

            //Func<int, string> CastFunc01 = Test.Cast;
            //C# 2.0 >> Functional Programming features
            Func<int, string> CastFunc02 = delegate (int X)
                                            {
                                                return X.ToString();
                                            };

            // arrow function
            // Type of annonymous function >> C# 3.0
            // Lanmbda expression 
            // More readable / No type Inference / Smart
            // Clean 
            // => called as fatarrow, read as goesto 
            // lambda expression
            Func<int, string> CastFunc03 = (X) =>  X.ToString();
            // expression tree > self


            // var >> C# 10.0 , .net 6.0
            var CastFunc04 = delegate (int X)
            {
                return X.ToString();
            };

            var CastFunc05 = (int X) => X.ToString(); // syntax sugar

            //CastFunc.Invoke(6);
            //CastFunc(6);
        }
    }
    class CompareFunctions
    {
        //if (numbers[j] < (numbers[j + 1]))
        public static bool CompareDesc(int X, int Y) { return X < Y; }
        //if (numbers[j] > (numbers[j + 1]))
        public static bool CompareAsc(int X, int Y) { return X > Y; }

        // Compare Asc for Length
        public static bool CompareLengthAsc(string X, string Y) { return X?.Length > Y?.Length; }

        // Compare Desc for Length
        public static bool CompareLengthDesc(string X, string Y) { return X?.Length < Y?.Length; }
    }

    //static class Test
    //{
    //    public static string Cast(int X)
    //    {
    //        return X.ToString();
    //    }
    //}
}
