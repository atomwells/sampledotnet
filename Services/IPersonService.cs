using System.Collections.Generic;

namespace Sample_dot_net.Services
{
    public interface IPersonService
    {
        void AddPerson(Person person);
        List<Person> GetAllPersons();
        Person GetPersonByName(string name);
        void UpdatePerson(string name, Person updatedPerson);
        void DeletePerson(string name);
    }
}