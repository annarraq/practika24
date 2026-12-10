using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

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
            Client c1 = new Client("Иван", new Account("client", "123", "Client"));
            clients.Add(c1);

            Department dept = new Department("Библиотека");
            Employee e1 = new Employee("Анна", new Account("admin", "123", "Employee"), dept);
            employees.Add(e1);
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string pass = txtPassword.Password;

            Client currentClient = clients.Find(c => c.Acc.Login == login && c.Acc.Password == pass);
            if (currentClient != null)
            {
                ShowData("Клиент: " + currentClient.Name);
                EmployeePanel.Visibility = Visibility.Collapsed;
                BtnLogoutClient.Visibility = Visibility.Visible;
                dataGrid.ItemsSource = Library.AllBooks;
                return;
            }

            Employee currentEmp = employees.Find(emp => emp.Acc.Login == login && emp.Acc.Password == pass);
            if (currentEmp != null)
            {
                ShowData($"Сотрудник: {currentEmp.Name} (Отдел: {currentEmp.Dept.Title})");
                EmployeePanel.Visibility = Visibility.Visible;
                BtnLogoutClient.Visibility = Visibility.Collapsed;
                dataGrid.ItemsSource = Library.AllBooks;
                return;
            }

            MessageBox.Show("Неверный логин или пароль!");
        }

        private void BtnAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewTitle.Text) || string.IsNullOrWhiteSpace(txtNewAuthor.Text))
            {
                MessageBox.Show("Заполните название и автора!");
                return;
            }

            Library.AllBooks.Add(new Book(txtNewTitle.Text, txtNewAuthor.Text));

            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = Library.AllBooks;

            txtNewTitle.Clear();
            txtNewAuthor.Clear();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = Library.AllBooks;
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;

            txtLogin.Clear();
            txtPassword.Clear();
            dataGrid.ItemsSource = null;
        }

        private void ShowData(string welcomeText)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
            txtWelcome.Text = welcomeText;
        }
    }
}