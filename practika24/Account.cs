namespace Practice24
{
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } 

        public Account(string login, string password, string role)
        {
            Login = login;
            Password = password;
            Role = role;
        }
    }
}