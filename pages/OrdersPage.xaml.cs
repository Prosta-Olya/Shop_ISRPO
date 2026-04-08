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
    public partial class OrdersPage : Page
    {
        private readonly Users _currentUser;

        public OrdersPage(Users selectedUser)
        {
            InitializeComponent();

            if (selectedUser == null)
            {
                MessageBox.Show("Ошибка: пользователь не передан.", "Критическая ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                NavigationService?.GoBack();
                return;
            }

            _currentUser = selectedUser;

            this.Loaded += OrdersPage_Loaded;

            LoadOrders();
        }

        private void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var userOrders = DB.Context.Orders
                    .Where(o => o.CustomerId == _currentUser.Id)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                OrderGrid.ItemsSource = null;
                OrderGrid.ItemsSource = userOrders;

                if (!userOrders.Any())
                {
                    MessageBox.Show("У вас пока нет заказов.", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (OrderGrid.SelectedItem is Orders selectedOrder)
            {
                NavigationService?.Navigate(new pages.UserOrderPage(selectedOrder));
            }
            else
            {
                MessageBox.Show("Выберите заказ для просмотра.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }

        public void RefreshOrders()
        {
            LoadOrders();
        }
    }
}