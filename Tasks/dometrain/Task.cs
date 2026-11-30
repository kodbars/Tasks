using System;
using System.Collections.Generic;
using System.Text;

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


    }
}
