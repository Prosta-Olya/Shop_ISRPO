using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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
    /// <summary>
    /// Логика взаимодействия для UserOrderPage.xaml
    /// </summary>
    public partial class UserOrderPage : Page
    {

        public UserOrderPage(Orders order)
        {
            InitializeComponent();

            var loadedOrder = DB.Context.Orders
       .Include("OrderItems.Products")
       .FirstOrDefault(o => o.Id == order.Id);

            if (loadedOrder?.OrderItems != null)
            {
                OrderGrid.ItemsSource = loadedOrder.OrderItems.ToList();
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
