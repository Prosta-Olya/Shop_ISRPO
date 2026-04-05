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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage(Users selectedUser)
        {
            InitializeComponent();
            DataContext = selectedUser;
            UserGrid.ItemsSource = DB.Context.Users.ToList();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.AutorisationPage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (UserGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (UserGrid.SelectedItem is Users selectedUser)
            {
                if (selectedUser.RoleId!=1)
                {
                    selectedUser.RoleId = 1;
                    DB.Context.SaveChanges();
                    MessageBox.Show($"Пользователю {selectedUser.Login} назначена роль администратора", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserGrid.ItemsSource = DB.Context.Users.ToList();
                }
                else
                {
                    MessageBox.Show("Пользователь уже администратор", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (UserGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (UserGrid.SelectedItem is Users selectedUser)
            {
                if (selectedUser.RoleId != 2)
                {
                    selectedUser.RoleId = 2;
                    DB.Context.SaveChanges();
                    MessageBox.Show($"Пользователю {selectedUser.Login} назначена роль продавца", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserGrid.ItemsSource = DB.Context.Users.ToList();
                }
                else
                {
                    MessageBox.Show("Пользователь уже продавец", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (UserGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (UserGrid.SelectedItem is Users selectedUser)
            {
                if (selectedUser.RoleId != 0)
                {
                    selectedUser.RoleId = 0;
                    DB.Context.SaveChanges();
                    MessageBox.Show($"Пользователю {selectedUser.Login} назначена роль пользователя", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserGrid.ItemsSource = DB.Context.Users.ToList();
                }
                else
                {
                    MessageBox.Show("Пользователь уже пользователь", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
