using System.Collections.Generic;

namespace Practice24
{
    public class Client : User
    {
        public List<Book> Books { get; set; } = new List<Book>();

        public Client(string name, Account acc) : base(name, acc) { }
    }
}