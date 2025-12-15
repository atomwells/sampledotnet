using System.Collections.Generic;
using System.Linq;
using Sample_dot_net.Data;

namespace Sample_dot_net.Services
{
    public class PersonService : IPersonService
    {
        private readonly InMemoryDataStore _dataStore;

        public PersonService(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public void AddPerson(Person person)
        {
            _dataStore.Persons.Add(person);
        }

        public List<Person> GetAllPersons()
        {
            return _dataStore.Persons;
        }

        public Person GetPersonByName(string name)
        {
            return _dataStore.Persons.FirstOrDefault(p => p.Name == name);
        }

        public void UpdatePerson(string name, Person updatedPerson)
        {
            var person = GetPersonByName(name);
            if (person != null)
            {
                person.Name = updatedPerson.Name;
                person.Age = updatedPerson.Age;
            }
        }

        public void DeletePerson(string name)
        {
            var person = GetPersonByName(name);
            if (person != null)
            {
                _dataStore.Persons.Remove(person);
            }
        }
    }
}