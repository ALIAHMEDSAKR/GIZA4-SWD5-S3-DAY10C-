namespace Day10
{
    //It is important because a sorting algorithm shouldn't have to know what it is sorting; it only needs to know if it should swap two items.
    /*
     Implementing IComparable changes the game completely. It makes the objects themselves smart. 

    Because the class implements IComparable, it knows how to Compare by itself.
     */
    class Manager : Employee, IComparable<Employee> , ICloneable
    {
        public int CompareTo(Employee? other)
        {
            // What are the challenges and benefits of implementing multi-criteria sorting logic in generic methods?
            /*
             The Benefits
            Absolute Separation of Concerns: Your sorting loops (for i, for j) remain completely ignorant of the business logic.
            The algorithm just sorts. The delegate handles the rules.
            This means you never have to break your core generic sorting machine just to add a new business rule.

            Infinite Scalability: If your boss comes in tomorrow and says, "If the Salary and the Name are identical,
            sort them by Age," you just add one more if statement to your lambda. You don't have to rewrite your entire program.

            The Challenges
            Lambda Clutter (Readability Drop):
            Performance Hits: Sorting algorithms check the delegate a lot
            Null Reference Dangers: The more criteria you check, the more likely you are to crash. 
            If e1.Name happens to be null in the database, e1.Name.CompareTo() will instantly crash your whole application with a NullReferenceException. 
            You have to start writing extra code just to check for nulls.
             */
            if (other == null) return 1;
            if (Salary.CompareTo(other.Salary)  == 0) 
                return Name.CompareTo(other.Name);

            return Salary.CompareTo(other.Salary);
        }
        public static void ManagerDemo()
        {
            Manager m1 = new Manager { Name = "Alice", Salary = 90000 };
            Manager m2 = new Manager { Name = "Bob", Salary = 85000 };
            Manager m3 = new Manager { Name = "Charlie", Salary = 95000 };
            List<Manager> managers = new List<Manager> { m1, m2, m3 };
            Console.WriteLine("Before Sorting:");
            foreach (var manager in managers)
            {
                Console.WriteLine($"{manager.Name}: {manager.Salary}");
            }
            Manager[] managers1 = managers.ToArray();
            SortingTwo.Sort(managers1);
            managers = managers1.ToList();
            Console.WriteLine("\nAfter Sorting by Salary:");
            foreach (var manager in managers)
            {
                Console.WriteLine($"{manager.Name}: {manager.Salary}");
            }
        }

        private Manager InClone()
        {
            return new Manager
            {
                Name = this.Name,
                Salary = this.Salary,
            };
        }
        //How do constraints ensure type safety and improve reliability?
        /*
            Compile-Time Guarantees: A constraint (where T : ICloneable) is like a bouncer at a club. If a developer tries to pass a class into your generic method that does not have a .Clone() method, the compiler will instantly throw an error and refuse to build the program.

            Unlocking Capabilities: By default, the compiler assumes T is just a basic object. It doesn't know what properties or methods it has. By adding constraints, you "unlock" methods. Because you added ICloneable, the compiler safely allows you to type values[i].Clone() inside your generic algorithm without throwing an error.

            Preventing Runtime Crashes: Without constraints, you would have to guess what T is and try to force a conversion at runtime. If you guessed wrong, the program would crash while the user was using it. Constraints push all those checks to the exact moment you write the code.
         */
        public object Clone()
        {
            return InClone();
        }
    }


}
