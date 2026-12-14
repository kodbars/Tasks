using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tasks.dometrain
{
    internal class Task
    {
        public static void PrintNameAndColor()
        {
            // These strings are provided for you
            string name = "Alex";
            string favoriteColor = "Blue";

            // Your code here: Print the name on one line
            // Then print the favorite color on another line
            Console.WriteLine($"{name}\n{favoriteColor}");

        }

        public static void PrintGreeting()
        {
            Console.Write("Hello, ");
            Console.WriteLine("World!");
        }

        public static void GreetUser()
        {
            string str = Console.ReadLine();
            Console.WriteLine(str);
            // Read the user's name using Console.ReadLine()
            // Then print the name using Console.WriteLine()
        }

        public static void PrintWithComments()
        {
            //Test
            // TODO: Add a comment above this line explaining what the code does
            Console.WriteLine("Hello, World!");

            // TODO: Add a comment explaining this calculation
            int result = 5 + 3;
            Console.WriteLine(result);

            // TODO: Comment out the line below so it doesn't run
            //Console.WriteLine("This should NOT print");
        }

        /*Test*/
        public static int Calculate(int a, int b)
        {
            return a + b;
        }

        public static int DoubleNumber(int number)
        {
            // Create a variable to store the result
            // Multiply the number by 2
            // Then return it (send it back as the result)
            int a = 2 * number;
            return a;
        }

        public static double GetCircleConstant()
        {
            // Return the value of Pi from MathConstants
            return 3.14d; //MathConstants.Pi
        }

        public static int GetDaysInWeek()
        {
            // Return the number of days in a week from MathConstants
            return 7; //MathConstants.DaysInWeek
        }

        public static int GetHoursInDay()
        {
            // Return the number of hours in a day from MathConstants
            return 24; //MathConstants.HoursInDay
        }

        public static int DoubleValue(int value)
        {
            // Use var to store the value multiplied by 2
            // Return the result
            var a = value * 2;
            return a;
        }

        public static int GetAge()
        {
            // Declare an int variable called 'age' and assign it the value 25
            // Return the age variable
            int age = 25;
            return age;
        }

        public static int GetYear()
        {
            // Declare an int variable called 'year' and assign it the value 2024
            // Return the year variable
            int year = 2024;
            return year;
        }

        public static int GetTemperature()
        {
            // Declare an int variable called 'temperature' and assign it the value -5
            // Return the temperature variable
            int temperature = -5;
            return temperature;
        }

        public static int AddNumbers(int a, int b)
        {
            // Return the sum of a and b
            return a + b;
        }

        public static double GetBoilingPointFahrenheit()
        {
            // Declare a double variable and assign the boiling point of water in Fahrenheit
            // The boiling point of water is 212.0 degrees Fahrenheit
            // Your code here
            double a = 212.0d;
            return a;
        }

        public static double GetFreezingPointFahrenheit()
        {
            // Declare a double variable and assign the freezing point of water in Fahrenheit
            // The freezing point of water is 32.0 degrees Fahrenheit
            // Your code here
            double a = 32.0d;
            return a;
        }

        public static double GetAbsoluteZeroCelsius()
        {
            // Declare a double variable and assign absolute zero in Celsius
            // Absolute zero is -273.15 degrees Celsius
            // Your code here
            double a = -273.15d;
            return a;
        }

        public static double GetPi()
        {
            // Declare a double variable and assign the value of Pi
            // Pi is approximately 3.14159
            // Your code here
            double a = 3.14159d;
            return a;
        }

        public static double GetBodyTemperatureCelsius()
        {
            // Declare a double variable and assign normal human body temperature in Celsius
            // Normal body temperature is 37.0 degrees Celsius
            // Your code here
            double a = 37.0d;
            return a;
        }

        public static decimal AddPrices(decimal price1, decimal price2)
        {
            // Your code here
            return decimal.Add(price1, price2);
        }

        public static void PrintGreeting2()
        {
            // Step 1: Define a string variable called 'greeting' with the value "Hello, World!"

            // Step 2: Print the greeting to the console

            string greeting = "Hello, World!";
            Console.WriteLine(greeting);

        }

        public static void PrintConcatenation(string firstName, string lastName, int age)
        {
            // Use the + operator to concatenate strings
            // Remember: numbers must be converted to strings or concatenated with strings
            // Print three lines:
            // 1. Full name (firstName + space + lastName)
            // 2. A greeting with the name
            // 3. A message with the age
            Console.WriteLine($"{firstName} {lastName}");
            Console.WriteLine($"Hello, {firstName} {lastName}!");
            Console.WriteLine($"{firstName} {lastName} is {age} years old.");
        }

        public static void PrintFormattedMessage()
        {
            // Print a formatted message using escape sequences
            // Line 1: "Welcome to C#!"
            // Line 2: (empty line)
            // Line 3: Path: C:\Users\Documents
            // Line 4: 	Indented with a tab
            Console.WriteLine("\"Welcome to C#!\"");
            Console.WriteLine("");
            Console.WriteLine("Path: C:\\Users\\Documents");
            Console.WriteLine("\tIndented with a tab");
        }

        public static void PrintUserProfile(string name, int age, double height, decimal balance)
        {
            // Use string interpolation to print a formatted user profile
            // Print exactly 4 lines as shown in the expected results
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age} years old");
            Console.WriteLine($"Height: {height}m");
            Console.WriteLine($"Balance: ${balance}");
        }

        public static void PrintCharInfo(char c)
        {
            // Your code here
            // Print the character
            // Print whether it's a letter
            // Print whether it's a digit
            // Print whether it's uppercase
            Console.WriteLine(c);
            Console.WriteLine(char.IsLetter(c));
            Console.WriteLine(char.IsDigit(c));
            Console.WriteLine(char.IsUpper(c));
        }

        public static bool IsEligibleToVote(bool isAdult, bool isCitizen)
        {
            // Your code here
            return isAdult && isCitizen;
        }

        public static float GetTemperature2()
        {
            // Return a float value representing body temperature: 98.6
            // Remember to use the 'f' suffix!
            return 98.6f;
        }

        public static int Add(int a, int b)
        {
            // Your code here
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            // Your code here
            return a - b;
        }

        public static int Multiply(int a, int b)
        {
            // Your code here
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            // Your code here
            return a / b;
        }

        public static int GetRemainder(int dividend, int divisor)
        {
            // Your code here
            return dividend % divisor;
        }

        public static int Calculate(int a, int b, int c)
        {
            // Use parentheses to ensure (a + b) is calculated before multiplying by c
            return (a + b) * c;
        }

        // Use += to add amount to value and return the result
        public static int ApplyAdditionAssignment(int value, int amount)
        {
            // Your code here
            return amount += value;
        }

        // Use -= to subtract amount from value and return the result
        public static int ApplySubtractionAssignment(int value, int amount)
        {
            // Your code here
            return value -= amount;
        }

        // Use *= to multiply value by amount and return the result
        public static int ApplyMultiplicationAssignment(int value, int amount)
        {
            // Your code here
            return value *= amount;
        }

        // Use /= to divide value by amount and return the result
        public static int ApplyDivisionAssignment(int value, int amount)
        {
            // Your code here
            return value /= amount;
        }

        // Post-increment: returns the original value, then increments
        public static int PostIncrement(int value)
        {
            // Use value++ and return the result
            return value++;
        }

        // Pre-increment: increments first, then returns the new value
        public static int PreIncrement(int value)
        {
            // Use ++value and return the result
            return ++value;
        }

        // Post-decrement: returns the original value, then decrements
        public static int PostDecrement(int value)
        {
            // Use value-- and return the result
            return value--;
        }

        // Pre-decrement: decrements first, then returns the new value
        public static int PreDecrement(int value)
        {
            // Use --value and return the result
            return --value;
        }

        // Returns true if a equals b
        public static bool IsEqual(int a, int b)
        {
            // Your code here
            return a == b;
        }

        // Returns true if a does not equal b
        public static bool IsNotEqual(int a, int b)
        {
            // Your code here
            return a != b;
        }

        // Returns true if a is greater than b
        public static bool IsGreaterThan(int a, int b)
        {
            // Your code here
            return a > b;
        }

        // Returns true if a is less than b
        public static bool IsLessThan(int a, int b)
        {
            // Your code here
            return a < b;
        }

        // Returns true if a is greater than or equal to b
        public static bool IsGreaterOrEqual(int a, int b)
        {
            // Your code here
            return a >= b;
        }

        // Returns true if a is less than or equal to b
        public static bool IsLessOrEqual(int a, int b)
        {
            // Your code here
            return a <= b;
        }

        public static bool CanEnterPark(int age, bool hasTicket)
        {
            // Your code here
            return (age >= 5) && (hasTicket == true);
        }

        public static bool CheckCondition(int age, bool hasPermission)
        {
            // Your code here
            return (age >= 18) || (hasPermission == true);
        }

        public static bool IsAvailable(bool isBusy, bool isOnVacation)
        {
            // Your code here
            return !isBusy && !isOnVacation;
        }

        public static void CheckPositive(int number)
        {
            // Your code here
            // Print "The number is positive" only if number is greater than 0
            if (number > 0)
            {
                Console.WriteLine("The number is positive");
            }
        }

        public static void PrintEvenOrOdd(int number)
        {
            // Your code here
            // Print "Even" if the number is even
            // Print "Odd" if the number is odd
            if (number % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }
        }

        public static string GetLetterGrade(int score)
        {
            // Your code here
            if ((90 <= score) && (score <= 100))
            {
                return "A";
            }
            else if ((80 <= score) && (score <= 89))
            {
                return "B";
            }
            else if ((70 <= score) && (score <= 79))
            {
                return "C";
            }
            else if ((60 <= score) && (score <= 69))
            {
                return "D";
            }
            else if ((0 <= score) && (score <= 59))
            {
                return "F";
            }
            return "";
        }

        public static string ClassifyNumber(int number)
        {
            // Your code here
            if (number is 0 or 1)
            {
                return "edge";
            }
            else if (number is >= 2 and <= 9)
            {
                return "small positive";
            }
            else if (number is not > 0)
            {
                return "non-positive";
            }
            else if (number is >= 10 and <= 100)
            {
                return "medium";
            }
            else
            {
                return "large";
            }
        }

        public static string GetDayName(int dayNumber)
        {
            // Your code here
            switch (dayNumber)
            {
                case 1:
                    return "Monday";
                case 2:
                    return "Tuesday";
                case 3:
                    return "Wednesday";
                case 4:
                    return "Thursday";
                case 5:
                    return "Friday";
                case 6:
                    return "Saturday";
                case 7:
                    return "Sunday";
                default:
                    return "Invalid day";
            }
        }

        public static string GetDayName2(int dayNumber)
        {
            // Your code here - use a switch expression!
            return dayNumber switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid day",
            };
        }

        public static string GetAgeCategory(int age)
        {
            // Your code here
            return age >= 18 ? "Adult" : "Minor";
        }

        public static void PrintNumbers()
        {
            // Your code here
            // Use a while loop to print numbers 1 to 5
            int a = 1;
            while (a != 6)
            {
                Console.WriteLine(a);
                a++;
            }
        }

        public static void FixInfiniteLoop()
        {
            // This loop is broken - it runs forever!
            // Fix it so it counts from 1 to 5 and then stops

            int counter = 1;

            while (counter <= 5)
            {
                Console.WriteLine(counter);
                // Something is missing here...
                counter++;
            }
        }

        public static void DisplayMenu()
        {
            int a = 0;
            do
            {
                a++;
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Exit");
                Console.WriteLine("2. Say Hello");
                Console.WriteLine("3. Say Goodbye");
                Console.WriteLine($"Iteration: {a}");
            }
            while (a < 3);
        }

        public static void PrintNumbers2()
        {
            // Use a for loop to print numbers 1 to 10
            // Each number should be on its own line
            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine(i);
            }
        }

        public static void Countdown()
        {
            // Your code here
            // Print numbers from 5 down to 1, each on a new line
            for (int i = 5; i > 0; i--)
            {
                Console.WriteLine(i);
            }
        }

        public static void PrintFruits(string[] fruits)
        {
            // Use a foreach loop to print each fruit on a new line
            foreach (var item in fruits)
            {
                Console.WriteLine(item);
            }
        }

        public static void FindFirstDivisibleBySeven()
        {
            // Use a for loop to iterate from 1 to 100
            // Find the first number divisible by 7
            // Print it and use break to exit the loop immediately
            // Your code here

            for (int i = 1; i < 101; i++)
            {
                if (i % 7 == 0)
                {
                    Console.WriteLine(i);
                    break;
                }
            }
        }

        public static void PrintSkippingMultiplesOfThree()
        {
            // Print numbers 1 to 10, but skip multiples of 3
            // Use the continue statement to skip iterations
            for (int i = 1; i < 11; i++)
            {
                if (i % 3 == 0)
                {
                    continue;
                }
                Console.WriteLine(i);
            }
        }

        public static void PrintMultiplicationTable()
        {
            // Your code here
            // Print a 3x3 multiplication table
            // Each row should show: row * 1, row * 2, row * 3
            // Values separated by spaces, each row on a new line
            for (int i = 1; i < 4; i++)
            {
                for (int j = 1; j < 4; j++)
                {
                    if (j == 3)
                    {
                        Console.Write($"{i * j}");
                        break;
                    }
                    Console.Write($"{i * j} ");
                }
                Console.WriteLine();
            }
        }

        public static void Greet()
        {
            PrintGreeting1();
            // Call your private greeting method here
        }

        private static void PrintGreeting1()
        {
            Console.WriteLine("Hello, World!");
        }
        // Define a private method called PrintGreeting that prints "Hello, World!"
        // Your code here

        public static void PrintSum(int a, int b)
        {
            // Print the sum of a and b
            // Your code here
            Console.WriteLine(a + b);
        }

        public static int Square(int number)
        {
            // Your code here
            return number * number;
        }

        // Step 1: Create an Add method that takes two integers and returns their sum
        public static int Add2(int x, int y)
        {
            // Your code here
            return x + y;
        }

        // Step 2: Use the Add method's return value in a calculation
        // Calculate: Add(a, b) multiplied by c
        public static int Calculate2(int a, int b, int c)
        {
            // Your code here - call Add and use its result
            return Add2(a, b) * c;
        }

        // Create an Add method that takes 2 integers and returns their sum
        public static int Add3(int a, int b)
        {
            // Your code here
            return a + b;
        }

        // Create an overloaded Add method that takes 3 integers and returns their sum
        public static int Add3(int a, int b, int c)
        {
            // Your code here
            return a + b + c;
        }

        public static string CreateProfile(string name, int age, string city, bool isActive)
        {
            return $"{name}, {age}, {city}, {isActive}";
        }

        public static string CallWithNamedArguments(int scenario)
        {
            switch (scenario)
            {
                case 1:
                    return CreateProfile(name: "Alice", age: 25, city: "Paris", isActive: true);
                case 2:
                    return CreateProfile(name: "Bob", age: 30, city: "London", isActive: false);
                case 3:
                    return CreateProfile(name: "Carol", age: 22, city: "Tokyo", isActive: true);
                case 4:
                    return CreateProfile(name: "David", age: 40, city: "Berlin", isActive: false);
                default:
                    return "Invalid scenario";
            }
        }

        public static string Greet(string name, string prefix = "Hello")
        {
            return $"{prefix}, {name}!";
        }

        public static int SumAll(params int[] numbers)
        {
            // Your code here
            if (numbers != null)
            {
                return numbers.Sum();
            }
            return 0;
        }

        public static string SwapAndReturn(int a, int b)
        {
            // Call your own Swap method below to swap the values
            // Then use ResultFormatter.Format to return the result
            Swap(ref a, ref b);
            return $"{a}, {b}";
        }

        // Implement the Swap method that exchanges two integers using ref
        public static void Swap(ref int x, ref int y)
        {
            // Your code here - swap the values of x and y
            int save = x;
            x = y;
            y = save;
        }

        public static bool Divide(int dividend, int divisor, out int quotient, out int remainder)
        {
            // Use out parameters to return both the quotient and remainder
            // Return true if division was successful, false if divisor is zero
            // Hint: Use the helper method DivisionHelper.FormatResult to test your outputs
            if (divisor == 0)
            {
                quotient = 0;
                remainder = 0;
                return false;
            }
            quotient = dividend / divisor;
            remainder = dividend % divisor;
            return true;
        }

        // This wrapper method is used for testing - do not modify
        public static string DivideAndFormat(int dividend, int divisor)
        {
            bool success = Divide(dividend, divisor, out int quotient, out int remainder);
            return $"{success}, {quotient}, {remainder}";
        }

        public struct Point
        {
            public double X;
            public double Y;

            public Point(double x, double y)
            {
                X = x;
                Y = y;
            }
        }

        public class Solution
        {
            public static double DistanceFromOrigin(in Point point)
            {
                // Calculate the distance from origin (0, 0) to the point
                // Use the formula: sqrt(x² + y²)
                // The 'in' keyword means you cannot modify point.X or point.Y
                return Math.Sqrt(Math.Pow(point.X, 2) + Math.Pow(point.Y, 2));
            }
        }

        public static int[] BuildMultiples(int count, int step)
        {
            // Create an int array that holds 'count' elements
            // Fill each slot with the correct multiple of 'step'
            // Return the finished array
            if (count == 0)
                return new int[0];

            int[] array = new int[count];
            int j = 1;
            for (int i = 0; i < count; i++, j++)
            {
                array[i] = step * j;
            }
            return array;
        }

        public static void PrintFirstAndLast(int[] numbers)
        {
            // Print the first element on one line
            // Print the last element on the next line
            Console.WriteLine(numbers[0]);
            Console.WriteLine(numbers[^1]);
        }

        public static void PrintAllElements(int[] numbers)
        {
            // Use a for loop to print each element on its own line
            // Hint: Use numbers.Length to get the array size
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
        }

        public static void PrintNames(string[] names)
        {
            // Use foreach to print each name on its own line
            foreach (var item in names)
            {
                Console.WriteLine(item);
            }
        }

        public static void ModifyAndPrint(int[] numbers)
        {
            // Change the second element to 99
            // Then print the modified array
            // Your code here
            numbers[1] = 99;
            foreach (var item in numbers)
            {
                Console.WriteLine(item);
            }
        }

        public static void PrintGrid()
        {
            // Create a 3x3 two-dimensional array
            // Fill it with values 1-9 (row by row)
            // Print all values, one per line
            int[,] array = new int[3, 3];
            int count = 1;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = count;
                    Console.WriteLine(array[i, j]);
                    count++;
                }
            }
        }

        public static void PrintTriangle()
        {
            // Create a jagged array with 4 rows:
            // Row 0: [1]
            // Row 1: [1, 2]
            // Row 2: [1, 2, 3]
            // Row 3: [1, 2, 3, 4]
            // Then print each element separated by spaces, one row per line
            int[][] array =
            [
                [1],
                [1,2],
                [1,2,3],
                [1,2,3,4]
            ];
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(string.Join(" ", array[i]));
            }
        }

        public static int[] GetLastTwoElements(int[] numbers)
        {
            // Use range syntax to get the last two elements
            return numbers[^2..];
        }

        public static void PrintNames()
        {
            // Create a List<string> containing three names: "Alice", "Bob", "Charlie"
            // Then print each name on its own line
            List<string> arr = ["Alice", "Bob", "Charlie"];
            arr.ForEach(x => Console.WriteLine(x));
        }

        public static void AddItemsToList()
        {
            // Create an empty list of strings
            // Add three items: "Apple", "Banana", "Cherry"
            // Print each item on a separate line
            List<string> arr = [];
            arr.Add("Apple");
            arr.Add("Banana");
            arr.Add("Cherry");
            arr.ForEach(x => Console.WriteLine(x));
        }

        public static void PrintFirstAndLast(List<string> items)
        {
            // Your code here
            // Print the first item on one line
            // Print the last item on the next line
            Console.WriteLine(items[0]);
            Console.WriteLine(items[^1]);
        }

        public static List<string> RemoveItem(List<string> items, string itemToRemove)
        {
            // Your code here
            items.Remove(itemToRemove);
            return items;
        }

        public static string FindItem(List<string> items, string searchItem)
        {
            // Your code here
            if (items.Contains(searchItem))
            {
                return $"Found at index {items.IndexOf(searchItem)}";
            }
            return "Not found";
        }

        public static List<int> SortAscending(List<int> numbers)
        {
            // Your code here
            numbers.Sort();
            numbers.Reverse();
            return numbers;
        }

        public static Dictionary<string, int> CreateAgeDictionary()
        {
            // Your code here
            Dictionary<string, int> arr = new()
            {
                ["Alice"] = 25,
                ["Bob"] = 30,
                ["Charlie"] = 35
            };
            return arr;
        }

        public static string BuildAndRetrieve(string keyToRetrieve)
        {
            // Create a dictionary to store fruit colors
            // Add these items:
            //   "apple" -> "red"
            //   "banana" -> "yellow"
            //   "grape" -> "purple"
            // Return the value for the given key
            Dictionary<string, string> arr = new()
            {
                ["apple"] = "red",
                ["banana"] = "yellow",
                ["grape"] = "purple",
            };
            return arr[keyToRetrieve];
        }

        public static string GetValueSafely(Dictionary<string, int> inventory, string item)
        {
            // Your code here
            if (!inventory.ContainsKey(item))
            {
                return $"{item}: not found";
            }
            inventory.TryGetValue(item, out int test);
            return $"{item}: {test} in stock";
        }

        public static void PrintDictionary(Dictionary<string, int> dictionary)
        {
            // Your code here
            foreach (var (key, value) in dictionary)
            {
                Console.WriteLine($"{key}: {value}");
            }
        }

        //Классы и объекты ООП
        public static Person CreatePerson()
        {
            // Create and return a new Person instance
            return new Person();
        }

        public class Person
        {

        }

        public class Person2
        {
            // TODO: Add a public string field called Name

            // TODO: Add a public int field called Age
            public string Name;
            public int Age;
        }

        public static Person2 CreatePerson(string name, int age)
        {
            // Create a new Person object
            Person2 person2 = new()
            {
                Name = name,
                Age = age
            };
            // TODO: Set the Name and Age fields on the person object using the provided parameters

            // TODO: Return the person
            return person2;
        }

        public class Book
        {
            public string Title;
            public string Author;
            public int PageCount;
            public bool IsAvailable;

            public Book()
            {
                Title = "Untitled";
                Author = "Unknown";
                PageCount = 0;
                IsAvailable = true;
            }
            // TODO: Create a default constructor that sets:
            // - Title to "Untitled"
            // - Author to "Unknown"
            // - PageCount to 0
            // - IsAvailable to true
        }

        //public class Person
        //{
        //    public string Name;
        //    public int Age;

        //    // Create a parameterized constructor that takes name and age
        //    // Your code here
        //    public Person(string name, int age)
        //    {
        //        Name = name;
        //        Age = age;
        //    }
        //}

        //public class Solution
        //{
        //    public static string CreatePersonInfo(string name, int age)
        //    {
        //        // Create a Person using the parameterized constructor
        //        // Return a string in format: "Name: [name], Age: [age]"
        //        Person pers = new Person(name, age);
        //        return $"Name: {pers.Name}, Age: {pers.Age}";
        //    }
        //}


        //public class Person
        //{
        //    public string Name;
        //    public int Age;

        //    // TODO: Create a constructor that takes only a name parameter
        //    // Set Age to a default value of 0

        //    // TODO: Create a constructor that takes both name and age parameters
        //    public Person(string name)
        //    {
        //        Name = name;
        //        Age = 0;
        //    }

        //    public Person(string name, int age)
        //    {
        //        Name = name;
        //        Age = age;
        //    }

        //    public string GetInfo()
        //    {
        //        return $"{Name} is {Age} years old";
        //    }
        //}

        //public class Solution
        //{
        //    public static string CreatePerson(string name)
        //    {
        //        Person person = new Person(name);
        //        return person.GetInfo();
        //    }

        //    public static string CreatePersonWithAge(string name, int age)
        //    {
        //        Person person = new Person(name, age);
        //        return person.GetInfo();
        //    }
        //}


        //public class Product
        //{
        //    private string _name;
        //    private decimal _price;

        //    public string Name
        //    {
        //        get { return _name; }
        //        set { _name = value; }
        //    }
        //    public decimal Price
        //    {
        //        get { return _price; }
        //        set
        //        {
        //            if (value > 0)
        //            {
        //                _price = value;
        //            }

        //        }
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetProductInfo(string name, decimal price)
        //    {
        //        Product product = new Product();
        //        product.Name = name;
        //        product.Price = price;
        //        return $"{product.Name}: ${product.Price}";
        //    }
        //}


        //public class Person
        //{
        //    // TODO: Convert these fields to auto-properties
        //    public string Name { get; set; }
        //    public int Age { get; set; }
        //    public string Email { get; set; }

        //    public Person(string name, int age, string email)
        //    {
        //        Name = name;
        //        Age = age;
        //        Email = email;
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetPersonInfo(string name, int age)
        //    {
        //        var person = new Person(name, age, "test@example.com");
        //        return $"{person.Name}, {person.Age}, {person.Email}";
        //    }
        //}


        //public class Person
        //{
        //    public string Name { get; }
        //    public int BirthYear { get; }

        //    public Person(string name, int birthYear)
        //    {
        //        // Your code here
        //        Name = name;
        //        BirthYear = birthYear;
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetPersonInfo(string name, int birthYear)
        //    {
        //        Person person = new Person(name, birthYear);
        //        return $"{person.Name} was born in {person.BirthYear}";
        //    }
        //}


        //public class BankAccount
        //{
        //    public string AccountHolder { get; private set; }
        //    public decimal Balance { get; private set; }
        //    public BankAccount(string accountHolder, decimal balance)
        //    {
        //        AccountHolder = accountHolder;
        //        Balance = balance;
        //    }

        //    public decimal Deposit(decimal depositAmount)
        //    {
        //        return Balance += depositAmount;
        //    }

        //    public decimal Withdraw(decimal depositAmount)
        //    {
        //        if (Balance < depositAmount)
        //        {
        //            return -1m;
        //        }
        //        return Balance -= depositAmount;
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetBankAccountInfo(string accountHolder, decimal initialDeposit)
        //    {
        //        var account = new BankAccount(accountHolder, initialDeposit);
        //        return $"{account.AccountHolder}: {account.Balance}";
        //    }

        //    public static decimal DepositAndGetBalance(string accountHolder, decimal initialDeposit, decimal depositAmount)
        //    {
        //        var account = new BankAccount(accountHolder, initialDeposit);
        //        return account.Deposit(depositAmount);
        //    }

        //    public static decimal WithdrawAndGetBalance(string accountHolder, decimal initialDeposit, decimal withdrawAmount)
        //    {
        //        var account = new BankAccount(accountHolder, initialDeposit);
        //        return account.Withdraw(withdrawAmount);
        //    }
        //}


        //public class Person
        //{
        //    private string name;
        //    private int age;

        //    public Person(string name, int age)
        //    {
        //        this.name = name;
        //        this.age = age;
        //    }

        //    public string Describe()
        //    {
        //        return $"{name} is {age} years old";
        //    }
        //}

        //public class Solution
        //{
        //    public static string CreateAndDescribePerson(string name, int age)
        //    {
        //        Person person = new Person(name, age);
        //        return person.Describe();
        //    }
        //}


        //public class Person
        //{
        //    public string Name;
        //    public int Age;

        //    public string Greet()
        //    {
        //        return $"Hello, I'm {Name} and I'm {Age} years old.";
        //    }


        //}

        //public class Solution
        //{
        //    public static string GetPersonInfo(string name, int age)
        //    {
        //        Person person = new Person();
        //        person.Name = name;
        //        person.Age = age;
        //        return person.Greet();
        //    }
        //}



        //public class Solution
        //{
        //    public static string TestBankAccount(double initialDeposit, double withdrawAmount)
        //    {
        //        BankAccount bank = new BankAccount(initialDeposit);
        //        bool isBalance = bank.Withdraw(withdrawAmount);
        //        return $"Balance: {bank.GetBalance():F2}, Withdrawal: {(isBalance ? "Success" : "Failed")}";
        //    }
        //}

        //public class BankAccount
        //{
        //    private double balance;
        //    public BankAccount(double balance)
        //    {
        //        this.balance = balance;
        //    }

        //    public double GetBalance()
        //    {
        //        return balance;
        //    }

        //    public void Deposit(double amount)
        //    {
        //        balance += amount;
        //    }

        //    public bool Withdraw(double amount)
        //    {
        //        if (balance < amount)
        //        {
        //            return false;
        //        }
        //        balance -= amount;
        //        return true;
        //    }
        //}


        //public class Solution
        //{
        //    public static int GetInstanceCount()
        //    {
        //        Player.ResetCount();
        //        Player p1 = new Player("Alice");
        //        Player p2 = new Player("Bob");
        //        Player p3 = new Player("Charlie");
        //        return Player.GetCount();
        //    }

        //    public static int CreatePlayers(int count)
        //    {
        //        Player.ResetCount();
        //        for (int i = 0; i < count; i++)
        //        {
        //            Player p1 = new Player($"i");
        //        }
        //        return Player.GetCount();
        //    }
        //}


        //public class Solution
        //{
        //    private static int count;
        //    public static int GetNextId()
        //    {
        //        count++;
        //        return count;
        //    }

        //    public static int GetCurrentCount()
        //    {
        //        return count;
        //    }

        //    public static void ResetCounter()
        //    {
        //        count = 0;
        //    }
        //}

        public class MathUtilities
        {
            public static double CalculateCircleArea(double radius)
            {
                return Math.PI * Math.Pow(radius, 2);
            }
        }

        //public class Animal
        //{
        //    public string Name { get; set; }
        //    public int Age { get; set; }

        //    public Animal(string name, int age)
        //    {
        //        Name = name;
        //        Age = age;
        //    }

        //    public string Speak()
        //    {
        //        return "Some sound";
        //    }

        //    public string GetInfo()
        //    {
        //        return $"{Name} is {Age} years old";
        //    }
        //}

        //public class Dog : Animal
        //{
        //    public Dog(string name, int age) : base(name, age) { }
        //    public string Speak()
        //    {
        //        return $"Woof! My name is {Name}";
        //    }
        //}

        //public class Solution
        //{
        //    public static string MakeDogSpeak(string name, int age)
        //    {
        //        Dog dog = new Dog(name, age);
        //        return dog.Speak();
        //    }

        //    public static string GetDogInfo(string name, int age)
        //    {
        //        Dog dog = new Dog(name, age);
        //        return dog.GetInfo();
        //    }
        //}


        //public class Person
        //{
        //    public string Name { get; protected set; }

        //    public Person(string name)
        //    {
        //        Name = name;
        //    }

        //    public virtual string GetInfo()
        //    {
        //        return $"Name: {Name}";
        //    }
        //}

        //public class Employee : Person
        //{
        //    public string Department { get; private set; }


        //    public Employee(string name, string department) : base(name)
        //    {
        //        Department = department;
        //    }


        //    public override string GetInfo()
        //    {
        //        return base.GetInfo() + $", Department: {Department}";
        //    }
        //}

        //public class Solution
        //{
        //    public static string CreateEmployee(string name, string department)
        //    {
        //        Employee emp = new Employee(name, department);
        //        return emp.GetInfo();
        //    }
        //}


        //public class Solution
        //{
        //    public static string TestAnimalSpeak(string animalType)
        //    {
        //        switch (animalType.ToLower())
        //        {
        //            case "dog":
        //                return new Dog().Speak();
        //            case "cat":
        //                return new Cat().Speak();
        //            default:
        //                return new Animal().Speak();
        //        }
        //    }
        //}

        //public class Animal
        //{
        //    public virtual string Speak()
        //    {
        //        return "Some sound";
        //    }
        //}

        //public class Dog : Animal
        //{
        //    public override string Speak()
        //    {
        //        return "Woof!";
        //    }
        //}

        //public class Cat : Animal
        //{
        //    public override string Speak()
        //    {
        //        return "Meow!";
        //    }
        //}


        //public abstract class Shape
        //{
        //    public abstract double CalculateArea();
        //    public abstract double CalculatePerimeter();
        //}

        //public class Circle : Shape
        //{
        //    private double radius;
        //    public Circle(double radius)
        //    {
        //        this.radius = radius;
        //    }
        //    public override double CalculateArea()
        //    {
        //        return Math.PI * Math.Pow(radius, 2);
        //    }
        //    public override double CalculatePerimeter()
        //    {
        //        return 2.0d * Math.PI * radius;
        //    }
        //}

        //public class Rectangle : Shape
        //{
        //    private double width;
        //    private double height;
        //    public Rectangle(double width, double height)
        //    {
        //        this.width = width;
        //        this.height = height;
        //    }

        //    public override double CalculateArea()
        //    {
        //        return width * height;
        //    }
        //    public override double CalculatePerimeter()
        //    {
        //        return 2.0d * (width + height);
        //    }
        //}

        //public class Solution
        //{
        //    public static double GetCircleArea(double radius)
        //    {
        //        Circle circle = new Circle(radius);
        //        return Math.Round(circle.CalculateArea(), 2);
        //    }

        //    public static double GetCirclePerimeter(double radius)
        //    {
        //        Circle circle = new Circle(radius);
        //        return Math.Round(circle.CalculatePerimeter(), 2);
        //    }

        //    public static double GetRectangleArea(double width, double height)
        //    {
        //        Rectangle rect = new Rectangle(width, height);
        //        return Math.Round(rect.CalculateArea(), 2);
        //    }

        //    public static double GetRectanglePerimeter(double width, double height)
        //    {
        //        Rectangle rect = new Rectangle(width, height);
        //        return Math.Round(rect.CalculatePerimeter(), 2);
        //    }
        //}


        //public interface IMovable
        //{
        //    string Move();
        //}

        //public class Solution
        //{
        //    public static string TestMovement(IMovable movable)
        //    {
        //        return movable.Move();
        //    }
        //}

        //public class Car : IMovable
        //{
        //    public string Model { get; set; }

        //    public Car(string model)
        //    {
        //        Model = model;
        //    }

        //    public string Move()
        //    {
        //        return $"{Model} is driving on the road";
        //    }
        //}

        //public class Boat : IMovable
        //{
        //    public string Name { get; set; }

        //    public Boat(string name)
        //    {
        //        Name = name;
        //    }

        //    public string Move()
        //    {
        //        return $"{Name} is sailing on water";
        //    }
        //}

        //public class Airplane : IMovable
        //{
        //    public string FlightNumber { get; set; }

        //    public Airplane(string flightNumber)
        //    {
        //        FlightNumber = flightNumber;
        //    }

        //    public string Move()
        //    {
        //        return $"Flight {FlightNumber} is flying through the sky";
        //    }
        //}


        //public interface IMovable
        //{
        //    void Move(int distance);
        //    int TotalDistance { get; }
        //}

        //public class Solution
        //{
        //    public static int GetTotalDistanceTraveled(Car car, int[] movements)
        //    {
        //        foreach (var item in movements)
        //        {
        //            car.Move(item);
        //        }
        //        return car.TotalDistance;
        //    }
        //}

        //public class Car : IMovable
        //{
        //    public string Model { get; set; }
        //    public int TotalDistance { get; private set; }

        //    public Car(string model)
        //    {
        //        Model = model;
        //        TotalDistance = 0;
        //    }

        //    public void Move(int distance)
        //    {
        //        TotalDistance += distance;
        //    }
        //}


        //public interface IMovable
        //{
        //    string Move();
        //}

        //public interface ISoundMaker
        //{
        //    string MakeSound();
        //}

        //public class Solution
        //{
        //    public static string TestRobot(Robot robot)
        //    {
        //        return robot.Move() + " " + robot.MakeSound();
        //    }
        //}

        //public class Robot : IMovable, ISoundMaker
        //{
        //    public string Move()
        //    {
        //        return "Moving forward";
        //    }
        //    public string MakeSound()
        //    {
        //        return "Beep boop!";
        //    }
        //}


        //public interface IVehicle
        //{
        //    // Required property - all implementers must provide this
        //    string Brand { get; }

        //    // Default interface method - provides a default implementation
        //    // Classes can optionally override this method
        //    public string GetDescription()
        //    {
        //        return $"Vehicle: {Brand}";
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetVehicleInfo(IVehicle vehicle)
        //    {
        //        return vehicle.GetDescription();
        //    }
        //}

        //public class Bicycle : IVehicle
        //{
        //    public string Brand { get; }

        //    public Bicycle(string brand)
        //    {
        //        Brand = brand;
        //    }
        //}

        //public class Car : IVehicle
        //{
        //    public string Brand { get; }
        //    public int Horsepower { get; }

        //    public Car(string brand, int horsepower)
        //    {
        //        Brand = brand;
        //        Horsepower = horsepower;
        //    }

        //    public string GetDescription()
        //    {
        //        return $"Car: {Brand} ({Horsepower} HP)";
        //    }
        //}


        //public struct Point
        //{
        //    public int X;
        //    public int Y;
        //}

        //public class Solution
        //{
        //    public static string DescribePoint(int x, int y)
        //    {
        //        Point p;
        //        p.X = x;
        //        p.Y = y;
        //        return $"Point({p.X}, {p.Y})";
        //    }
        //}


        //public struct Player
        //{
        //    public string Name;
        //    public int Health;
        //    public int Score;

        //    public Player(string name, int health, int score)
        //    {
        //        Name = name;
        //        Health = health;
        //        Score = score;
        //    }

        //    public void TakeDamage(int damage)
        //    {
        //        Health -= damage;
        //        if (Health < 0) Health = 0;
        //    }
        //}

        //public class Solution
        //{
        //    public static int GetOriginalHealthAfterModifyingCopy(int initialHealth, int damageToApply)
        //    {
        //        Player p = new Player("Bob", initialHealth, 0);
        //        Player p2 = p;
        //        p2.TakeDamage(damageToApply);
        //        return p.Health;
        //    }
        //}


        //Перечисления enum
        //public enum DayOfWeek
        //{
        //    Sunday,
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday,
        //    Saturday
        //}

        //public class Solution
        //{
        //    public static string GetDayType(DayOfWeek day)
        //    {
        //        if ((int)day is > 0 and < 6)
        //        {
        //            return "Weekday";
        //        }
        //        return "Weekend";
        //    }
        //}


        //public enum DayOfWeek
        //{
        //    Sunday = 0,
        //    Monday = 1,
        //    Tuesday = 2,
        //    Wednesday = 3,
        //    Thursday = 4,
        //    Friday = 5,
        //    Saturday = 6
        //}

        //public class Solution
        //{
        //    public static int GetEnumValue(DayOfWeek day)
        //    {
        //        return (int)day;
        //    }
        //}


        //public class Solution
        //{
        //    public static string GetDayType(DayOfWeek day)
        //    {
        //        switch ((int)day)
        //        {
        //            case 1:
        //            case 2:
        //            case 3:
        //            case 4:
        //            case 5:
        //                return "Weekday";
        //            case 0:
        //                return "Weekend";
        //            default:
        //                return "Weekend";
        //        }
        //    }
        //}


        //record что-то новое
        //public record Person(string Name, int Age);

        //public class Solution
        //{
        //    public static Person CreatePerson(string name, int age)
        //    {
        //        Person p = new Person(name, age);
        //        return p;
        //    }

        //    public static string GetPersonInfo(Person person)
        //    {
        //        return $"Name: {person.Name}, Age: {person.Age}";
        //    }

        //    public static bool ArePeopleEqual(Person person1, Person person2)
        //    {
        //        return person1 == person2;
        //    }
        //}


        //record с изменением через with
        //public record Person(string Name, int Age);

        //public record Product(string Name, decimal Price, int Stock);

        //public record Employee(string Name, string Title, int Salary);

        //public static Person UpdateAge(Person person, int newAge)
        //{
        //    return person with { Age = newAge };
        //}

        //public static Product ApplyDiscount(Product product, decimal newPrice)
        //{
        //    return product with { Price = newPrice };
        //}

        //public static Employee Promote(Employee employee, string newTitle, int salaryIncrease)
        //{

        //    return employee with { Title = newTitle, Salary = employee.Salary + salaryIncrease };
        //}

        //Исключения Exception
        //public static void SafeDivide(int dividend, int divisor)
        //{
        //    try
        //    {
        //        Console.WriteLine($"Result: {dividend / divisor}");
        //    }
        //    catch (DivideByZeroException ex)
        //    {
        //        Console.WriteLine("Error: Cannot divide by zero!");
        //    }
        //}


        //public static void PrintExceptionMessage(string input)
        //{
        //    try
        //    {
        //        Console.WriteLine($"Parsed: {int.Parse(input)}");
        //    }
        //    catch (FormatException ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}



        //public static void ProcessInput(string numberText, string divisorText)
        //{
        //    try
        //    {
        //        Console.WriteLine($"Result: {(int.Parse(numberText) / int.Parse(divisorText))}");
        //    }
        //    catch (FormatException ex)
        //    {
        //        Console.WriteLine("Error: Invalid number format");
        //    }
        //    catch (DivideByZeroException ex)
        //    {
        //        Console.WriteLine("Error: Cannot divide by zero");
        //    }
        //}



        //public static void ProcessNumber(string input)
        //{
        //    try
        //    {
        //        Console.WriteLine(int.Parse(input) * 2);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Invalid input");
        //    }
        //    finally
        //    {
        //        Console.WriteLine("Done");
        //    }
        //}



        //public static int CalculateSquareRoot(int number)
        //{
        //    if (number < 0)
        //    {
        //        throw new ArgumentException("Number cannot be negative");
        //    }
        //    return (int)Math.Sqrt(number);
        //}



        //public class InvalidAgeException : Exception
        //{
        //    public int ProvidedAge { get; }

        //    public InvalidAgeException(string message, int providedAge)
        //        : base(message)
        //    {
        //        ProvidedAge = providedAge;
        //    }
        //}
        //public static void ValidateAge(int age)
        //{
        //    if (age is >= 0 and <= 150)
        //    {

        //    }
        //    else if (age < 0)
        //    {
        //        throw new InvalidAgeException($"Age cannot be negative. Received: {age}", age);
        //    }
        //    else
        //    {
        //        throw new InvalidAgeException($"Age cannot exceed 150. Received: {age}", age);
        //    }
        //}

        //public static string Describe(int age)
        //{
        //    try
        //    {
        //        ValidateAge(age);
        //        return "Valid";
        //    }
        //    catch (InvalidAgeException ex)
        //    {
        //        return $"{ex.Message} (ProvidedAge: {ex.ProvidedAge})";
        //    }
        //}



        //Generic обобщенные классы
        //public class Box<T>
        //{
        //    public T Value;
        //    public Box(T Value)
        //    {
        //        this.Value = Value;
        //    }
        //}
        //public static Box<T> CreateBox<T>(T value)
        //{
        //    return new Box<T>(value);
        //}

        //public static T GetBoxValue<T>(Box<T> box)
        //{
        //    return box.Value;
        //}



        //public class Box<T>
        //{
        //    public T Value { get; set; }

        //    public Box(T value)
        //    {
        //        Value = value;
        //    }
        //}

        //public class Solution
        //{
        //    public static (Box<int>, Box<string>) CreateBoxes(int number, string text)
        //    {
        //        return (new Box<int>(number), new Box<string>(text));
        //    }

        //    public static string GetBoxContents(int number, string text)
        //    {
        //        var boxes = CreateBoxes(number, text);
        //        return $"Int: {boxes.Item1.Value}, String: {boxes.Item2.Value}";
        //    }
        //}



        //дженерик метод
        //public static string Print<T>(T value)
        //{
        //    return $"Value: {value}, Type: {typeof(T).Name}";
        //}



        //Ограничения дженериков
        //public class Solution
        //{
        //    public static T CreateInstance<T>() where T : new()
        //    {
        //        return new T();
        //    }
        //}

        //public class Person
        //{
        //    public string Name { get; set; } = "Unknown";
        //    public int Age { get; set; } = 0;
        //}


        //Делегаты и события
        //public delegate int MathOperation(int x, int y);
        //public static int ApplyOperation(int a, int b, MathOperation operation)
        //{
        //    return operation(a, b);
        //}

        //public static int Add(int x, int y) => x + y;
        //public static int Subtract(int x, int y) => x - y;
        //public static int Multiply(int x, int y) => x * y;
        //public static int Divide(int x, int y) => x / y;



        //public delegate string Greeter(string name);

        //public class Solution
        //{
        //    public static string FormalGreeting(string name)
        //    {
        //        return $"Good day, {name}. How may I assist you?";
        //    }

        //    public static string CasualGreeting(string name)
        //    {
        //        return $"Hey {name}! What's up?";
        //    }

        //    public static string ShortGreeting(string name)
        //    {
        //        return $"Hi {name}!";
        //    }

        //    public static string ExecuteGreeting(string name, Greeter greeter)
        //    {
        //        return greeter(name);
        //    }
        //}



        //public static string ExecuteActions(string[] messages, Action<string, List<string>> logger)
        //{
        //    List<string> array = new List<string>();
        //    foreach (var item in messages)
        //    {
        //        logger(item, array);
        //    }
        //    return string.Join("\n", array);
        //}

        //public static void LogMessage(string message, List<string> output)
        //{
        //    output.Add($"[LOG] {message}");
        //}

        //public static void LogWithTimestamp(string message, List<string> output)
        //{
        //    output.Add($"[2024-01-01] {message}");
        //}


        //У делегата Func последний всегда возвращаемое значение
        //public static int Calculate(int a, int b, Func<int, int, int> operation)
        //{
        //    return operation(a, b);
        //}


        //public static int ApplyTransform(int number, Func<int, int> transform)
        //{
        //    return transform(number);
        //}

        //public static Func<int, int> GetDoubler()
        //{
        //    return x => x * 2;
        //}

        //public static Func<int, int> GetSquarer()
        //{
        //    return x => (int)Math.Pow(x, 2);
        //}

        //public static Func<int, int> GetNegator()
        //{
        //    return x => -x;
        //}



        //public static int ProcessNumber(int number, Func<int, int> processor)
        //{
        //    return processor(number);
        //}

        //public static int RunComplexProcessing(int number)
        //{


        //    Func<int, int> complexProcessor = x =>
        //    {
        //        if (x < 0)
        //        {
        //            x = -1 * x;
        //        }
        //        return x * 2 + 10;
        //    };

        //    return ProcessNumber(number, complexProcessor);
        //}



        //События Events
        //EventHandler и EventHandler<T> - встроенные делегаты
        //public class TemperatureMonitor
        //{
        //    public event EventHandler<int> TemperatureAlert;

        //    public void CheckTemperature(int temperature)
        //    {
        //        if (temperature >= 100)
        //        {
        //            TemperatureAlert?.Invoke(this, temperature);
        //        }
        //    }
        //}

        //public class Solution
        //{
        //    public static void RunTemperatureMonitor(int[] temperatures)
        //    {
        //        var monitor = new TemperatureMonitor();
        //        monitor.TemperatureAlert += (y, x) => Console.WriteLine($"ALERT: Temperature is {x} degrees!");

        //        foreach (int temp in temperatures)
        //        {
        //            monitor.CheckTemperature(temp);
        //        }
        //    }
        //}



        //public delegate void OrderHandler(string orderName);

        //public class OrderProcessor
        //{
        //    public event OrderHandler OrderReceived;
        //    public event OrderHandler OrderCompleted;

        //    public void ProcessOrder(string orderName)
        //    {
        //        OrderReceived?.Invoke(orderName);

        //        OrderCompleted?.Invoke(orderName);
        //    }
        //}

        //public class Solution
        //{
        //    public static void RunOrderSystem(string[] orderNames)
        //    {
        //        OrderProcessor processor = new OrderProcessor();
        //        processor.OrderReceived += (x) => Console.WriteLine($"Order received: {x}");
        //        processor.OrderCompleted += (x) => Console.WriteLine($"Order completed: {x}");

        //        foreach (string order in orderNames)
        //        {
        //            processor.ProcessOrder(order);
        //        }
        //    }
        //}



        //LINQ
        //public static int GetFirstElement(List<int> numbers)
        //{
        //    return numbers.FirstOrDefault();
        //}



        //public static List<int> GetEvenNumbersDoubled(List<int> numbers)
        //{
        //    return (from p in numbers
        //            where p % 2 == 0
        //            select p * 2).ToList();
        //}


        //Отложенное выполнение Where - просто пример такой возможности
        //var query = numbers.Where(n => n > 3);
        //var list = query.ToList();

        //public static List<int> GetEvenNumbers(List<int> numbers)
        //{
        //    return numbers.Where(x => x % 2 == 0).ToList();
        //}


        //Создание нового списка с новыми значениями
        //public static List<int> GetSquares(List<int> numbers)
        //{
        //    return numbers.Select(x => (int)Math.Pow(x, 2)).ToList();
        //}


        //Сортировка по возростанию
        //public static List<string> SortNamesAlphabetically(List<string> names)
        //{
        //    return names.OrderBy(x => x).ToList();
        //}


        //Сортировка со вторым значением сортировки ThenBy
        //public static List<string> SortByLastNameThenFirstName(List<string> fullNames)
        //{
        //    return fullNames.OrderBy(x => x.Split(" ")[1]).ThenBy(x => x.Split(" ")[0]).ToList();
        //}



        //public static int CountPositiveNumbers(List<int> numbers)
        //{
        //    return numbers.Where(x => x > 0).Count();
        //}

        //public static int SumEvenNumbers(List<int> numbers)
        //{
        //    return numbers.Where(x => x % 2 == 0).Sum();
        //}



        //public static double GetAverageScore(List<int> scores)
        //{
        //    return scores.Average();
        //}

        //public static int GetMinimumScore(List<int> scores)
        //{
        //    return scores.Min();
        //}

        //public static int GetMaximumScore(List<int> scores)
        //{
        //    return scores.Max();
        //}



        //public static string GetFirstLongName(List<string> names, int minLength)
        //{
        //    if (names.Where(x => x.Length >= minLength).Count() == 0)
        //    {
        //        return "No match found";
        //    }
        //    return names.FirstOrDefault(x => x.Length >= minLength);
        //}



        //public class User
        //{
        //    public string Username { get; set; }
        //    public string Email { get; set; }

        //    public User(string username, string email)
        //    {
        //        Username = username;
        //        Email = email;
        //    }
        //}
        //public static string FindUserByEmail(List<User> users, string email)
        //{
        //    if (users.Where(x => x.Email.Equals(email)).Count() == 0)
        //    {
        //        return "Not Found";
        //    }
        //    return users.SingleOrDefault(x => x.Email.Equals(email)).Username;
        //}



        //public static bool HasAnyNegative(List<int> numbers)
        //{
        //    return numbers.Any(x => x < 0);
        //}

        //public static bool AreAllPositive(List<int> numbers)
        //{
        //    return numbers.All(x => x > 0);
        //}



        //public static async Task<string> DelayedGreetingAsync(string name, int delayMs)
        //{
        //    await Task.Delay(delayMs);
        //    return $"Hello, {name}!";
        //}


        //считывание файла асинхронно
        //public static async Task<string> ReadFileAsync(string filePath)
        //{
        //    return $"Content: {await File.ReadAllTextAsync(filePath)}";
        //}



        //public static async Task<int> SumOfThreeDelaysAsync(int value1, int delay1, int value2, int delay2, int value3, int delay3)
        //{
        //    Task<int> task1 = ProcessValueAsync(value1, delay1);
        //    Task<int> task2 = ProcessValueAsync(value2, delay2);
        //    Task<int> task3 = ProcessValueAsync(value3, delay3);

        //    var result = await Task.WhenAll(task1, task2, task3);
        //    return result.Sum();
        //}

        //private static async Task<int> ProcessValueAsync(int value, int delayMs)
        //{
        //    await Task.Delay(delayMs);
        //    return value * 2;
        //}



        //public static async Task<string> FirstToCompleteAsync(string message1, int delay1, string message2, int delay2, string message3, int delay3)
        //{
        //    Task<string> task1 = DelayedMessageAsync(message1, delay1);
        //    Task<string> task2 = DelayedMessageAsync(message2, delay2);
        //    Task<string> task3 = DelayedMessageAsync(message3, delay3);
        //    Task<string> d = await Task.WhenAny(task1, task2, task3);

        //    return d.Result;
        //}

        //private static async Task<string> DelayedMessageAsync(string message, int delayMs)
        //{
        //    await Task.Delay(delayMs);
        //    return message;
        //}



        //String строки
        //public static void ConvertToUpperCase(string text)
        //{
        //    Console.WriteLine(text.ToUpper());
        //}

        //public static void ConvertToLowerCase(string text)
        //{
        //    Console.WriteLine(text.ToLower());
        //}


        //public static string CleanupText(string text)
        //{
        //    return text.Trim();
        //}



        //public static string GetFirstFiveCharacters(string text)
        //{
        //    if (text.Length < 5)
        //    {
        //        return text;
        //    }
        //    return text.Substring(0, 5);
        //}



        //Замена текста в тексте
        //public static string ReplaceWord(string sentence, string oldWord, string newWord)
        //{
        //    return sentence.Replace(oldWord, newWord);
        //}



        //public static void PrintWords(string sentence)
        //{
        //    foreach (var item in sentence.Split(' '))
        //    {
        //        Console.WriteLine(item);
        //    }
        //}



        //public static string JoinWords(string[] words, string separator)
        //{
        //    return string.Join(separator, words);
        //}



        //public static int FindWordPosition(string text, string word)
        //{
        //    if (!text.Contains(word))
        //    {
        //        return -1;
        //    }
        //    return text.IndexOf(word);
        //}



        //Проверка наличия подстроки в строке
        //public static bool IsTextFile(string filename)
        //{
        //    return filename.EndsWith(".txt");
        //}

        //public static bool IsHttpsUrl(string url)
        //{
        //    return url.StartsWith("https://");
        //}


        //public static bool AreEqualIgnoreCase(string text1, string text2)
        //{
        //    return string.Equals(text1, text2, StringComparison.OrdinalIgnoreCase);
        //}

        //public static int CompareStrings(string text1, string text2)
        //{
        //    return string.Compare(text1, text2);
        //}

        //public static bool AreExactlyEqual(string text1, string text2)
        //{
        //    return text1 == text2;
        //}



        //public static string FormatAsCurrency(decimal amount)
        //{
        //    return string.Format(CultureInfo.InvariantCulture, "{0:C}", amount); //Валюта
        //}

        //public static string FormatAsNumber(double value)
        //{
        //    return string.Format(CultureInfo.InvariantCulture, "{0:N}", value); //Точка после запятой
        //}

        //public static string FormatAsPercent(double ratio)
        //{
        //    return string.Format(CultureInfo.InvariantCulture, "{0:P}", ratio); //Пооценты * 100% 
        //}



        ////Интерполяция строк со спецификаторами формата
        //public static string FormatAsCurrency(decimal amount)
        //{
        //    return $"{amount:C}";
        //}

        //public static string FormatAsPercent(double ratio)
        //{
        //    return $"{ratio:P}";
        //}

        //public static string FormatAsNumber(int value)
        //{
        //    return $"{value:N0}";
        //}



        //public static string BuildReport(string title, string[] items)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.AppendLine(title);
        //    for (int i = 0; i < title.Length; i++)
        //    {
        //        sb.Append("-");
        //    }
        //    for (int i = 0; i < items.Length; i++)
        //    {
        //        sb.AppendLine();
        //        sb.Append($"{i + 1}. {items[i]}");
        //    }
        //    return sb.ToString();
        //}


        //DateTime Даты дата
        //public static void PrintDateAndTime()
        //{
        //    DateTime date = DateTime.Now;
        //    Console.WriteLine($"{date.Year}-{date.Month}-{date.Day}");
        //    Console.WriteLine($"{date.Hour}:{date.Minute}:{date.Second}");
        //}



        //public static void PrintBirthday()
        //{
        //    DateTime date = new DateTime(1990, 7, 4, 14, 30, 0);
        //    Console.Write(date.ToString("M/d/yyyy h:m:ss tt"));
        //}



        //public static string FormatAsIso(DateTime date)
        //{
        //    return date.ToString("yyyy-MM-dd");
        //}

        //public static string FormatAsLongDate(DateTime date)
        //{
        //    return date.ToString("MMMM dd, yyyy");
        //}

        //public static string FormatAsCustom(DateTime date)
        //{
        //    return date.ToString("dd/MM/yyyy");
        //}



        //public static bool IsValidDate(string dateString)
        //{
        //    return DateTime.TryParse(dateString, out _);
        //}

        //public static DateTime ParseDate(string dateString)
        //{
        //    return DateTime.Parse(dateString);
        //}

        //public static string ParseAndFormat(string dateString, string format)
        //{
        //    if (!DateTime.TryParse(dateString, out _))
        //    {
        //        return "Invalid";
        //    }
        //    return DateTime.Parse(dateString).ToString(format);
        //}



        //public static DateTime AddDaysToDate(DateTime date, int days)
        //{
        //    return date.AddDays(days);
        //}

        //public static DateTime AddMonthsToDate(DateTime date, int months)
        //{
        //    return date.AddMonths(months);
        //}

        //public static DateTime AddYearsToDate(DateTime date, int years)
        //{
        //    return date.AddYears(years);
        //}

        //public static int GetDaysBetween(DateTime start, DateTime end)
        //{
        //    return (int)(end - start).TotalDays;
        //}



        //public static int GetDaysBetween(DateTime startDate, DateTime endDate)
        //{
        //    return Math.Abs((endDate - startDate).Days);
        //}



        //public static bool IsInFuture(DateTime date)
        //{
        //    return date > DateTime.Now;
        //}



        //public static string GetDayOfWeek(int year, int month, int day)
        //{
        //    return new DateOnly(year, month, day).ToString("dddd");
        //}




        //public static string FormatTime(int hour, int minute, int second)
        //{
        //    return new TimeOnly(hour, minute, second).ToString("HH:mm:ss");
        //}

        //public static int GetMinutesUntil(int currentHour, int currentMinute, int targetHour, int targetMinute)
        //{

        //    return (int)Math.Abs((new TimeOnly(targetHour, targetMinute) - new TimeOnly(currentHour, currentMinute)).TotalMinutes);
        //}

        //public static bool IsBusinessHours(int hour, int minute)
        //{
        //    var start = new TimeOnly(9, 0);
        //    var now = new TimeOnly(hour, minute);
        //    var end = new TimeOnly(17, 0);
        //    return start <= now && now < end;
        //}




        //Nullable 
        //public static string CheckNullableValue(int? number)
        //{
        //    if (!number.HasValue)
        //    {
        //        return "No value";
        //    }
        //    return $"Has value: {number}"; //number.Value эквивалентно 
        //}




        //public static int GetValueOrDefault(int? number, int defaultValue)
        //{
        //    return number ?? defaultValue;
        //}




        //public static string DescribeStrings(string? nullableText, string regularText)
        //{
        //    return $"Nullable: {nullableText ?? "null"}, Regular: {regularText}";
        //}




        //public static int GetNameLength(Person? person)
        //{
        //    return person?.Name?.Length ?? 0;
        //}




        //public static int GetStringLength(string? text, bool isGuaranteedNotNull)
        //{
        //    if (!isGuaranteedNotNull)
        //    {
        //        return text?.Length ?? -1;
        //    }
        //    return text!.Length;
        //}




        //Проверка типов с помощью is
        //        Почему стоит использовать is вместо GetType()? Посчитал важным
        //// Using is - cleaner and handles null safely
        //if (value is string)
        //{
        //    Console.WriteLine("It's a string!");
        //}

        //// Using GetType() - throws if null, more verbose
        //if (value != null && value.GetType() == typeof(string))
        //{
        //    Console.WriteLine("It's a string!");
        //}

        //public static bool IsString(object value)
        //{
        //    return value is string;
        //}




        //public static string DescribeValue(object value)
        //{
        //    if (value is int i)
        //        return $"Integer: {i * 2}";
        //    else if (value is string s)
        //        return $"String: {s.ToUpper()}";
        //    else if (value is double d)
        //        return $"Double: {d:N2}";
        //    else if (value is bool b)
        //        return $"Boolean: {(b ? "yes" : "no")}";
        //    else
        //        return "Unknown type";
        //}




        //public static string HandleObject(object value)
        //{
        //    return value switch
        //    {
        //        int i => $"Integer: {i}",
        //        double d => $"Double: {d:F2}",
        //        string s => $"String: {s.ToUpper()}",
        //        bool b => $"Boolean: {b}",
        //        null => $"Null value",
        //        _ => "Unknown type"
        //    };
        //}




        //public static string ClassifyPerson(Person person)
        //{
        //    return person switch
        //    {
        //        { Age: < 18 } => "Minor",
        //        { Age: >= 65 } => "Senior",
        //        { IsEmployed: true, Age: > 18 and < 64 } => "Working Adult",
        //        { IsEmployed: false, Age: > 18 and < 64 } => "Unemployed Adult"
        //    };
        //}


        //public static string CategorizeAge(int age)
        //{
        //    return age switch
        //    {
        //        < 0 => "Invalid",
        //        < 2 => "Infant",
        //        < 13 => "Child",
        //        < 20 => "Teenager",
        //        < 65 => "Adult",
        //        >= 65 => "Senior"
        //    };
        //}




        //public static string GetDayType(int dayNumber)
        //{
        //    return dayNumber switch
        //    {
        //        1 => "Monday - Start of work week",
        //        2 => "Tuesday - Early week",
        //        3 => "Wednesday - Midweek",
        //        4 => "Thursday - Late week",
        //        5 => "Friday - End of work week",
        //        6 => "Saturday - Weekend",
        //        7 => "Sunday - Weekend",
        //        _ => "Invalid day"
        //    };
        //}





        //public static string ClassifyNumber(object value)
        //{
        //    return value switch
        //    {
        //        int i when i < 0 => "Negative integer",
        //        int i1 when i1 == 0 => "Zero",
        //        int i2 when i2 > 1 && i2 < 10 => "Small positive integer",
        //        int i3 when i3 > 10 => "Large positive integer",
        //        double d when d < 0 => "Negative decimal",
        //        double d1 when d1 >= 0 => "Non-negative decimal",
        //        string s when string.IsNullOrEmpty(s) => "Empty string",
        //        string s1 when !string.IsNullOrEmpty(s1) => "Non-empty string",
        //        null => "Null value",
        //        _ => "Unknown type"
        //    };
        //}



        //Кортежи
        //public static (string, int) CreatePersonTuple(string name, int age)
        //{
        //    return (name, age);
        //}



        //public static (string Name, int Age, string City) CreateNamedPersonTuple(string name, int age, string city)
        //{
        //    return (Name: name, Age: age, City: city);
        //}

        //public static string GetPersonDescription(string name, int age, string city)
        //{
        //    (string Name, int Age, string City) nac = (name, age, city);
        //    return $"{nac.Name} is {nac.Age} years old and lives in {nac.City}";
        //}




        //public static (int Min, int Max) FindMinMax(int[] numbers)
        //{
        //    return (numbers.Min(), numbers.Max());
        //}



        //Деконструктор кортежа
        //public static string DeconstructPerson((string Name, int Age, string City) person)
        //{
        //    var (name, age, city) = person;
        //    return $"{name} is {age} years old and lives in {city}";
        //}


        //Анонимный класс
        //public static string DescribeProduct(string name, decimal price, int quantity)
        //{
        //    var product = new { Name = name, Price = price, Quantity = quantity };
        //    return $"Product: {product.Name}, Price: ${product.Price:F2}, Qty: {product.Quantity}";
        //}



        //Метод расширения, обязательно: Статический класс, Статический метод, Ключевое слово this, Тип первого параметра
        //public static class StringExtensions
        //{
        //    public static int WordCount(this string text)
        //    {
        //        return text.Split(' ').Count(x => x.Length > 0);
        //    }
        //}



        //Атрибуты
        //[Obsolete("Use NewCalculation instead. This method will be removed in version 2.0.")]
        //public static string OldCalculation(int x, int y)
        //{
        //    return $"Result: {x + y}";
        //}

        //public static string GetObsoleteMessage()
        //{
        //    return OldCalculation(5, 3);
        //}



        //Свой атрибут
        //[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
        //public class AuthorAttribute : Attribute
        //{
        //    public string Name { get; }
        //    public string Version { get; set; } = "1.0";

        //    public AuthorAttribute(string Name)
        //    {
        //        this.Name = Name;
        //    }
        //}

        //public class Solution
        //{
        //    public static string GetAuthorInfo(Type type)
        //    {
        //        if (type != typeof(Calculator) && type != typeof(StringHelper))
        //        {
        //            return "No author information";
        //        }
        //        var attr = type.GetCustomAttribute<AuthorAttribute>();
        //        return $"Author: {attr.Name}, Version: {attr.Version}";
        //    }
        //}

        //[Author("John Smith", Version = "2.0")]
        //public class Calculator
        //{
        //    public int Add(int a, int b) => a + b;
        //}

        //[Author("Jane Doe")]
        //public class StringHelper
        //{
        //    public string Reverse(string s) => new string(s.ToCharArray().Reverse().ToArray());
        //}


        //Файл с Dispose()
        //public class LockedResource : IDisposable
        //{
        //    private static readonly HashSet<string> _lockedResources = new HashSet<string>();
        //    private readonly string _resourceName;
        //    private bool _disposed = false;

        //    public string ResourceName => _resourceName;
        //    public bool IsLocked => !_disposed;

        //    public LockedResource(string resourceName)
        //    {
        //        if (string.IsNullOrEmpty(resourceName))
        //            throw new ArgumentException("Resource name cannot be empty", nameof(resourceName));

        //        if (_lockedResources.Contains(resourceName))
        //            throw new InvalidOperationException($"Resource '{resourceName}' is already locked");

        //        _resourceName = resourceName;
        //        _lockedResources.Add(resourceName);
        //    }

        //    public string Process(string content)
        //    {
        //        if (_disposed)
        //            throw new ObjectDisposedException(nameof(LockedResource));

        //        return $"[{_resourceName}] Processed: {content}";
        //    }

        //    public static bool IsAvailable(string resourceName)
        //    {
        //        return !_lockedResources.Contains(resourceName);
        //    }

        //    public void Dispose()
        //    {
        //        if (!_disposed)
        //        {
        //            _lockedResources.Remove(_resourceName);
        //            _disposed = true;
        //        }
        //    }
        //}

        //Решение к Dispose()
        //public static string ProcessLockedResource(string resourceName, string content)
        //{
        //    using (var resourse = new LockedResource(resourceName))
        //    {
        //        return resourse.Process(content);
        //    }
        //}

        //public static bool IsResourceAvailable(string resourceName)
        //{
        //    return LockedResource.IsAvailable(resourceName);
        //}

        //public static string ProcessThenReport(string resourceName, string content)
        //{
        //    string s;
        //    using (var resourse = new LockedResource(resourceName))
        //    {
        //        s = resourse.Process(content);
        //    }
        //    return $"Result: {s}, ReleasedAfterUse: {LockedResource.IsAvailable(resourceName)}";
        //}




        //Init-Only Properties ключевое слово init позволяет только один раз назначить значение свойству во время создания объекта
        //public class Solution
        //{
        //    public static string CreateAndDescribePerson(string name, int age, string city)
        //    {
        //        var person = new Person
        //        {
        //            Name = name,
        //            Age = age,
        //            City = city
        //        };
        //        return $"Name: {person.Name}, Age: {person.Age}, City: {person.City}";
        //    }
        //}

        //public class Person
        //{
        //    public string Name { get; init; }
        //    public int Age { get; init; }
        //    public string City { get; init; }
        //}




        //Модификатор required (C# 11+) помечает свойства, которые обязательно должны быть установлены во время инициализации объекта.
        //public class Solution
        //{
        //    public static string CreateProduct(string name, decimal price, string category)
        //    {
        //        var product = new Product
        //        {
        //            Name = name,
        //            Price = price,
        //            Category = category
        //        };
        //        return $"Product: {product.Name}, Price: ${product.Price:F2}, Category: {product.Category}";
        //    }
        //}

        //public class Product
        //{
        //    public required string Name { get; init; }
        //    public required decimal Price { get; init; }
        //    public required string Category { get; init; }
        //}




        //Необработанные строковые литералы (C# 11+) позволяют писать строки без экранирования специальных символов. Они начинаются и заканчиваются как минимум тремя двойными кавычками (""")
        //public static string CreatePersonJson(string name, int age, string city)
        //{
        //    return $$"""
        //    {
        //        "name": "{{name}}",
        //        "age": {{age}},
        //        "city": "{{city}}"
        //    }
        //    """;
        //}




        //Выражения коллекций (C# 12+) предоставляют лаконичный способ создания массивов, списков и других коллекций с помощью синтаксиса [...].
        //public static int[] CreateNumberArray(int first, int second, int third, int fourth, int fifth)
        //{
        //    return [first, second, third, fourth, fifth];
        //}




        //Оператор spread .. (C# 12+) позволяет «разворачивать» или распаковывать элементы одной коллекции внутри другой. Это невероятно удобно для объединения массивов, списков или любых перечисляемых коллекций.
        //public static int[] MergeArrays(int[] first, int[] second)
        //{
        //    return [.. first, .. second];
        //}




        //Первичные конструкторы (C# 12+) позволяют объявлять параметры конструктора прямо в объявлении класса, избавляя от шаблонного кода (boilerplate) для простых классов.
        //public class Employee(string name, string department, int yearsOfService)
        //{
        //    public string Name => name;
        //    public string Department => department;
        //    public int YearsOfService => yearsOfService;

        //    public string GetDescription()
        //    {
        //        return $"{Name} works in {Department} for {yearsOfService} years";
        //    }
        //}

        //public class Solution
        //{
        //    public static string DescribeEmployee(string name, string department, int yearsOfService)
        //    {
        //        var employee = new Employee(name, department, yearsOfService);
        //        return employee.GetDescription();
        //    }
        //}



        //Неявное преобразование
        //public static double ConvertToDouble(int number)
        //{
        //    return number;
        //}



        //Явное преобразование (Casting)
        //public static int CastToInt(double value)
        //{
        //    return (int)value;
        //}



        //Класс Convert
        //public static string ConvertValues(string numberString, double decimalValue, bool boolValue)
        //{
        //    return $"{Convert.ToInt32(numberString) + Convert.ToInt32(decimalValue)}:{Convert.ToString(boolValue)}";
        //}



        //Методы Parse
        //public static int ParseStringToInt(string numberString)
        //{
        //    return int.Parse(numberString);
        //}



        //Методы TryParse
        //public static int SafeParseToInt(string input, int defaultValue)
        //{
        //    if (int.TryParse(input, out int n))
        //    {
        //        return n;
        //    }
        //    return defaultValue;
        //}



        //Арифметика с проверкой переполнения
        //checked блок проверяет переполнение значимого типа по типу int и выбрасывает исключение(OverflowException) если тип переполнен
        //public static string SafeMultiply(int a, int b)
        //{
        //    string s = string.Empty;
        //    try
        //    {
        //        checked
        //        {
        //            s = $"{a * b}";
        //        }

        //    }
        //    catch (OverflowException ex)
        //    {
        //        s = "overflow";
        //    }
        //    return s;
        //}



        //Непроверяемая арифметика (Unchecked Arithmetic)
        //unchecked разрешает переполнение и не выбрасывает исключение. Зачем? В некоторых организациях это может быть запрещено, а данный способ разрешает это выполнять
        //public static int UncheckedAdd(int a, int b)
        //{
        //    unchecked
        //    {
        //        return a + b;
        //    }
        //}



        //Запись текстовых файлов
        //Когда вы вызываете File.WriteAllText, среда выполнения открывает (или создает) файл, записывает всю строку и автоматически закрывает дескриптор.
        //public static void WriteToFile(string filePath, string content)
        //{
        //    File.WriteAllText(filePath, content);
        //    Console.WriteLine($"Successfully wrote to {filePath}");
        //    Console.WriteLine($"Content: {content}");
        //}



        //Чтение текстовых файлов
        //File.ReadAllText — это самый простой способ прочитать весь текстовый файл в строку в C#. Он открывает файл, считывает все содержимое, закрывает его и возвращает текст.
        //public static void ReadAndPrintFile(string filePath)
        //{
        //    if (File.Exists(filePath))
        //    {
        //        Console.Write(File.ReadAllText(filePath));
        //    }
        //}




        //Работа со строками файла
        //public static string[] ReadFileLines(string filePath)
        //{
        //    return File.ReadAllLines(filePath);
        //}



        //Проверка существования файла
        //public static string SafeReadFile(string filePath)
        //{
        //    if (File.Exists(filePath))
        //    {
        //        return File.ReadAllText(filePath);
        //    }
        //    return "File not found";
        //}



        //Работа с путями
        //public static string BuildFilePath(string directory, string fileName)
        //{
        //    return Path.Combine(directory, fileName); //Безопасная конкатенация пути к файлу
        //}

        //public static string GetFileNameFromPath(string filePath)
        //{
        //    return Path.GetFileName(filePath); //Извлекает имя файла с расширением
        //}

        //public static string GetFileExtension(string filePath)
        //{
        //    return Path.GetExtension(filePath); //Извлекает расширение файла с точкой
        //}



        //Сериализация JSON
        //public static string SerializeProduct(string name, decimal price, int quantity)
        //{
        //    Product p = new Product
        //    {
        //        Name = name,
        //        Price = price,
        //        Quantity = quantity
        //    };

        //    return JsonSerializer.Serialize(p);
        //}




        //Десериализация JSON
        //public static Product DeserializeProduct(string json)
        //{
        //    return JsonSerializer.Deserialize<Product>(json);
        //}



        //Что такое HttpClient?
        //HttpClient — это основной класс в .NET для отправки HTTP-запросов и получения HTTP-ответов от веб-сервисов и API.
        //public static HttpClient CreateHttpClient()
        //{
        //    HttpClient cl = new();
        //    return cl;
        //}



        //Выполнение GET-запросов с помощью HttpClient
        //public static async Task<string> FetchContent(string url)
        //{
        //    using HttpClient cl = new();
        //    return await cl.GetStringAsync(url);
        //}



        //HttpResponseMessage
        //public static async Task<int> GetStatusCode(string url)
        //{
        //    using HttpClient cl = new();
        //    HttpResponseMessage response = await cl.GetAsync(url);
        //    return (int)response.StatusCode; //возвращает код статуса
        //}

        //public static async Task<bool> IsRequestSuccessful(string url)
        //{
        //    using HttpClient cl = new();
        //    HttpResponseMessage response = await cl.GetAsync(url);
        //    return response.IsSuccessStatusCode; //возвращает true при коде ответа 200-299
        //}

        //public static async Task<string> ReadResponseContent(string url)
        //{
        //    using HttpClient cl = new();
        //    HttpResponseMessage response = await cl.GetAsync(url);
        //    return await response.Content.ReadAsStringAsync(); //возвращает тело ответа
        //}



        //Коды состояния HTTP
        //public static async Task<string> CheckStatusCode(string url)
        //{
        //    using HttpClient cl = new();
        //    HttpResponseMessage response = await cl.GetAsync(url);
        //    return response.StatusCode switch
        //    {
        //        HttpStatusCode.OK => "OK",
        //        HttpStatusCode.NotFound => "Not Found",
        //        _ => "Error"
        //    };
        //}



        //Что такое BaseAddress?
        //public static async Task<string> FetchWithBaseAddress(string baseUrl, string relativePath)
        //{
        //    using HttpClient cl = new();
        //    cl.BaseAddress = new Uri(baseUrl); //Устанавливает базовый адрес. Например https://api.example.com/ и его можно использовать в относительном пути
        //    return await cl.GetStringAsync(relativePath);
        //}



        //Выполнение POST-запросов
        //public static async Task<int> PostData(string url, string data)
        //{
        //    using HttpClient cl = new();
        //    var content = new StringContent(data, Encoding.UTF8, "text/plain");
        //    var response = await cl.PostAsync(url, content);
        //    return (int)response.StatusCode;
        //}



        //Отправка JSON в POST-запросах
        //using System;
        //using System.Net.Http;
        //using System.Net.Http.Json;
        //using System.Text;
        //using System.Text.Json;
        //using System.Threading.Tasks;

        //public class Solution
        //    {
        //        public static async Task<int> PostJsonContent(string url, string name, int age)
        //        {
        //            using HttpClient cl = new();
        //            string json = JsonSerializer.Serialize(new Person() { Name = name, Age = age });
        //            var content = new StringContent(json, Encoding.UTF8, "application/json");
        //            var response = await cl.PostAsync(url, content);
        //            return (int)response.StatusCode;
        //        }

        //        public static async Task<int> PostWithJsonExtension(string url, string name, int age)
        //        {
        //            using HttpClient cl = new();
        //            var response = await cl.PostAsJsonAsync(url, new Person() { Name = name, Age = age });
        //            return (int)response.StatusCode;
        //        }
        //    }

        //    public class Person
        //    {
        //        public string Name { get; set; }
        //        public int Age { get; set; }
        //    }



        //Десериализация JSON-ответов
        //public class User
        //{
        //    public string Name { get; set; }
        //    public int Age { get; set; }
        //    public string Email { get; set; }
        //}

        //public class Solution
        //{
        //    public static async Task<string> GetUserName(string url)
        //    {
        //        using HttpClient cl = new();
        //        var json = await cl.GetStringAsync(url);
        //        var options = new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        };
        //        User user = JsonSerializer.Deserialize<User>(json, options);
        //        return user.Name;
        //    }

        //    public static async Task<int> GetUserAge(string url)
        //    {
        //        using HttpClient cl = new();
        //        var json = await cl.GetStringAsync(url);
        //        var options = new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        };
        //        User user = JsonSerializer.Deserialize<User>(json, options);
        //        return user.Age;
        //    }
        //}



        //Заголовки HTTP-запросов
        //public static async Task<string> FetchWithHeaders(string url, string authToken, string acceptType)
        //{
        //    using HttpClient cl = new();
        //    cl.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken}");
        //    cl.DefaultRequestHeaders.Add("Accept", acceptType);
        //    return await cl.GetStringAsync(url);
        //}



        //Обработка ошибок HTTP
        //public static async Task<string> SafeFetch(string url)
        //{
        //    try
        //    {
        //        using HttpClient cl = new();
        //        var response = await cl.GetAsync(url);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            return "Success";
        //        }
        //        return "Failed";
        //    }
        //    catch (HttpRequestException)
        //    {
        //        return "Failed";
        //    }
        //}



        //Запросы PUT и DELETE
        //public static async Task<int> ExecuteRequest(string url, string method, string jsonContent = null)
        //{
        //    using HttpClient cl = new();
        //    if (method.ToUpper() == "PUT")
        //    {
        //        var content = new StringContent(jsonContent);
        //        var response = await cl.PutAsync(url, content);
        //        return (int)response.StatusCode;
        //    }
        //    else if (method.ToUpper() == "DELETE")
        //    {
        //        var response = await cl.DeleteAsync(url);
        //        return (int)response.StatusCode;
        //    }
        //    return 500;
        //}




        //Асинхронные HTTP-операции
        //public static async Task<string[]> FetchAllConcurrently(string[] urls)
        //{
        //    using HttpClient cl = new();
        //    var tasks = urls.Select(url => cl.GetStringAsync(url));
        //    return await Task.WhenAll(tasks); //такое решение запускает несколько запросов асинхронно 
        //}



        //Коллекции params в C# 13
        //public static int SumAll(params List<int> numbers)
        //{
        //    return numbers.Sum();
        //}



        //Тип Lock в C# 13
        //public class Solution
        //{
        //    private static int _counter = 0;
        //    private static readonly Lock _lock = new Lock();

        //    public static int IncrementCounter(int times)
        //    {
        //        // Reset counter for each test
        //        _counter = 0;

        //        // Create multiple threads that increment the counter
        //        Thread[] threads = new Thread[times];

        //        for (int i = 0; i < times; i++)
        //        {
        //            threads[i] = new Thread(() => SafeIncrement());
        //            threads[i].Start();
        //        }

        //        // Wait for all threads to complete
        //        foreach (var thread in threads)
        //        {
        //            thread.Join();
        //        }

        //        return _counter;
        //    }

        //    private static void SafeIncrement()
        //    {
        //        using (_lock.EnterScope())
        //        {
        //            _counter++;
        //        }
        //    }
        //}



        //Partial-свойства в C# 13
        //public partial class Person
        //{
        //    public string FirstName { get; set; } = "";
        //    public string LastName { get; set; } = "";
        //    public int BirthYear { get; set; }

        //    public partial string FullName { get; }
        //    public partial int Age { get; }

        //    public string Summary => $"{FullName} is {Age} years old";
        //}

        //public partial class Person
        //{
        //    public partial string FullName
        //    {
        //        get => $"{FirstName} {LastName}";
        //    }

        //    public partial int Age
        //    {
        //        get
        //        {
        //            return 2024 - BirthYear;
        //        }
        //    }
        //}



        //Ключевое слово field в C# 14
        //public class EmailValidator
        //{

        //    public string Email
        //    {
        //        get => field;
        //        set
        //        {
        //            if (value.Contains('@') && !string.IsNullOrEmpty(value))
        //            {
        //                field = value;
        //            }
        //            else
        //            {
        //                throw new ArgumentException("Invalid email format");
        //            }
        //        }
        //    }
        //}

        
        //Решение задачи. Разбиение на статьи
    }
}
