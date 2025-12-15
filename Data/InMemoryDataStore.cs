using System.Collections.Generic;

namespace Sample_dot_net.Data
{
    public class InMemoryDataStore
    {
        public List<Person> Persons { get; } = new List<Person>();
    }
}