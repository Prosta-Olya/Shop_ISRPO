using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shop.pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private Users _currentUser = new Users();
        public RegisterPage()
        {
            InitializeComponent();
            DataContext = _currentUser;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.AutorisationPage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentUser.fio))
                errors.AppendLine("Укажите ФИО");
            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите Login");
            if (string.IsNullOrWhiteSpace(_currentUser.Password))
                errors.AppendLine("Укажите пароль");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentUser.Id == 0)
            {
                _currentUser.RoleId = 0;
                DB.Context.Users.Add(_currentUser);
            }
            try
            {
                DB.Context.SaveChanges();

                if (_currentUser.RoleId == 0)
                {
                    var existingCustomer = DB.Context.Customers.FirstOrDefault(c => c.UserId == _currentUser.Id);

                    if (existingCustomer == null)
                    {
                        Customers customer = new Customers
                        {
                            UserId = _currentUser.Id,
                            Phone = "",
                            Email = "",
                            Address = ""
                        };
                        DB.Context.Customers.Add(customer);
                        DB.Context.SaveChanges();
                    }
                }

                MessageBox.Show("Информация сохранена", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new pages.LKPage(DataContext as Users));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
