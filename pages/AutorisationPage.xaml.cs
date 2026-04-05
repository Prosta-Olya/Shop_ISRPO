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
    /// Логика взаимодействия для AutorisationPage.xaml
    /// </summary>
    public partial class AutorisationPage : Page
    {
        private Users _currentUser = new Users();
        public AutorisationPage()
        {
            InitializeComponent();
            DataContext = _currentUser;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            var existingUser = DB.Context.Users.FirstOrDefault(u => u.Login == _currentUser.Login && u.Password == _currentUser.Password);
            if (existingUser == null)
            {
                errors.AppendLine("неверный логин или пароль");
            }
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (existingUser.RoleId == 1)
            {
                MessageBox.Show("Добро пожаловать " + existingUser.fio, "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new pages.AdminPage(selectedUser: existingUser));
            }
            else if (existingUser.RoleId == 2)
            {
                MessageBox.Show("Добро пожаловать " + existingUser.fio, "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new pages.SellerPage());
            }
            else
            {
                MessageBox.Show("Добро пожаловать " + existingUser.fio, "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new pages.LKPage(selectedUser: existingUser));
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.RegisterPage());
        }
    }
}
