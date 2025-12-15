using System;

namespace Sample_dot_net.Utils
{
    public static class ProgramHelper
    {
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Sample .NET Application!");
        }

        public static void PrintMenu()
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Add Person");
            Console.WriteLine("2. List Persons");
            Console.WriteLine("3. Calculate Sum");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");
        }

        public static int GetIntInput()
        {
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input. Please enter a number: ");
            }
            return result;
        }
    }
}