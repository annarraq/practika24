namespace Practice24
{
    public class User
    {
        public string Name { get; set; }
        public Account Acc { get; set; }

        public User(string name, Account acc)
        {
            Name = name;
            Acc = acc;
        }
    }
}