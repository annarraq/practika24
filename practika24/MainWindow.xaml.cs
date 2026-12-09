using System.Collections.Generic;
using System.Windows;

namespace Practice24
{
    public partial class MainWindow : Window
    {
        private List<Client> clients = new List<Client>();
        private List<Employee> employees = new List<Employee>();

        public MainWindow()
        {
            InitializeComponent();
            SetupData();
        }

        private void SetupData()
        {
            Book b1 = new Book("Война и мир", "Толстой");
            Book b2 = new Book("Преступление и наказание", "Достоевский");
            Book b3 = new Book("Мастер и Маргарита", "Булгаков");

            Client c1 = new Client("Иван", new Account("client", "123", "Client"));
            c1.Books.Add(b1);
            c1.Books.Add(b2);
            clients.Add(c1);

            Department dept = new Department("Библиотека");
            Employee e1 = new Employee("Анна", new Account("admin", "123", "Employee"), dept);
            e1.Books.Add(b1);
            e1.Books.Add(b2);
            e1.Books.Add(b3);
            employees.Add(e1);
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string pass = txtPassword.Password;

            Client currentClient = clients.Find(c => c.Acc.Login == login && c.Acc.Password == pass);
            if (currentClient != null)
            {
                ShowData("Клиент: " + currentClient.Name, currentClient.Books);
                return;
            }

            // Ищем сотрудника
            Employee currentEmp = employees.Find(emp => emp.Acc.Login == login && emp.Acc.Password == pass);
            if (currentEmp != null)
            {
                ShowData($"сотрудник: {currentEmp.Name} (отдел: {currentEmp.Dept.Title})", currentEmp.Books);
                return;
            }

            MessageBox.Show("неверный логин или пароль!");
        }

        private void ShowData(string welcomeText, List<Book> books)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
            txtWelcome.Text = welcomeText;
            dataGrid.ItemsSource = books;
        }
    }
}