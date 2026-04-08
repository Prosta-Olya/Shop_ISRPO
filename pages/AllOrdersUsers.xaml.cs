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
using System.Data.Entity;

namespace Shop.pages
{
    public partial class AllOrdersUsers : Page
    {
        public AllOrdersUsers()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = DB.Context.Orders
                    .Include("Customers")
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                OrderGrid.ItemsSource = orders;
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
                ChangeStatusCycle(selectedOrder);
            }
            else
            {
                MessageBox.Show("Выберите заказ из списка", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ChangeStatusCycle(Orders order)
        {
            try
            {
                var currentStatus = order.Status?.Trim().ToLower();

                if (currentStatus == "оформлен" || currentStatus == "оформленный" || currentStatus == "created")
                {
                    order.Status = "отправлен";
                }
                else if (currentStatus == "отправлен" || currentStatus == "отправленный" || currentStatus == "shipped")
                {
                    order.Status = "доставлен";
                }
                else if (currentStatus == "доставлен" || currentStatus == "доставленный" || currentStatus == "delivered")
                {
                    order.Status = "оформлен";
                }
                else
                {
                    order.Status = "отправлен";
                }

                DB.Context.Entry(order).State = EntityState.Modified;
                DB.Context.SaveChanges();

                MessageBox.Show($"Статус заказа #{order.Id} изменён на: {order.Status}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статуса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                DB.Context.Entry(order).Reload();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
