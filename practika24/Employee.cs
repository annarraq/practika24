using System.Collections.Generic;

namespace Practice24
{
    public class Employee : User
    {
        public Department Dept { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();

        public Employee(string name, Account acc, Department dept) : base(name, acc)
        {
            Dept = dept;
        }
    }
}