using System;
using Sample_dot_net.Services;
using Sample_dot_net.Data;

namespace Sample_dot_net
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dependency injection setup (simple)
            var dataStore = new InMemoryDataStore();
            var personService = new PersonService(dataStore);
            var calculator = new Calculator();

            var app = new App(personService, calculator);
            app.Run();
        }
    }
}