using System;
using Sample_dot_net.Services;
using Sample_dot_net.Data;
using Sample_dot_net.Utils;

namespace Sample_dot_net
{
    public class App
    {
        private readonly IPersonService _personService;
        private readonly ICalculator _calculator;

        public App(IPersonService personService, ICalculator calculator)
        {
            _personService = personService;
            _calculator = calculator;
        }

        public void Run()
        {
            ProgramHelper.PrintWelcomeMessage();

            while (true)
            {
                ProgramHelper.PrintMenu();
                int choice = ProgramHelper.GetIntInput();

                switch (choice)
                {
                    case 1:
                        AddPerson();
                        break;
                    case 2:
                        ListPersons();
                        break;
                    case 3:
                        CalculateSum();
                        break;
                    case 4:
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        private void AddPerson()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = ProgramHelper.GetIntInput();

            Person person = new Person { Name = name, Age = age };
            _personService.AddPerson(person);
            Console.WriteLine("Person added successfully.");
        }

        private void ListPersons()
        {
            var persons = _personService.GetAllPersons();
            if (persons.Count == 0)
            {
                Console.WriteLine("No persons found.");
                return;
            }

            foreach (var person in persons)
            {
                person.Greet();
            }
        }

        private void CalculateSum()
        {
            Console.Write("Enter first number: ");
            int a = ProgramHelper.GetIntInput();
            Console.Write("Enter second number: ");
            int b = ProgramHelper.GetIntInput();

            int sum = _calculator.Add(a, b);
            Console.WriteLine($"Sum: {sum}");
        }
    }
}