using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для LKPage.xaml
    /// </summary>
    public partial class LKPage : Page
    {
        private ObservableCollection<Products> listSelectedProducts = new ObservableCollection<Products>();
        decimal price = 0;
        Users user;
        public LKPage(Users selectedUser)
        {
            InitializeComponent();
            this.Loaded += LKPage_Loaded;
            ProductGrid.ItemsSource = DB.Context.Products.ToList();
            categoryFilter.ItemsSource = DB.Context.Category.ToList();

            ListProduct.ItemsSource = listSelectedProducts;
            ListProduct.DisplayMemberPath = "Title";

            user = selectedUser;
        }

        private void LKPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshProductList();
        }

        private void RefreshProductList()
        {
            if (categoryFilter.SelectedItem is Category selectedCategory)
            {
                var dataRegion = DB.Context.Products
                    .Where(c => c.IdCategory == selectedCategory.Id)
                    .ToList();
                ProductGrid.ItemsSource = dataRegion;
            }
            else
            {
                ProductGrid.ItemsSource = DB.Context.Products.ToList();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.AutorisationPage());
        }

        private void categoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshProductList();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductGrid.SelectedItem as Products;

            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для добавления");
                return;
            }

            var cartItem = new Products
            {
                Id = selectedProduct.Id,
                Title = selectedProduct.Title,
                Price = selectedProduct.Price,
                Count = 1,
                IdCategory = selectedProduct.IdCategory,
            };
            listSelectedProducts.Add(cartItem);
            price += cartItem.Price;

            MessageBox.Show($"Товар \"{selectedProduct.Title}\" добавлен в корзину!");

            finalPrice.Text = $"Итоговая стоимость: {price}";
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ListProduct.SelectedItem as Products;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления");
                return;
            }

            if (MessageBox.Show($"Вы хотите удалить товар \"{selectedProduct.Title}\"?",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    price -= selectedProduct.Price;
                    listSelectedProducts.Remove(selectedProduct);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                var existingUser = DB.Context.Users.FirstOrDefault(u => u.Id == user.Id);

                if (existingUser == null)
                {
                    MessageBox.Show(
                        $"Ошибка: Пользователь с Id={user.Id} не найден в базе данных!\n\n" +
                        $"Возможно, вы не авторизованы или пользователь не сохранен в БД.\n\n" +
                        $"Проверьте:\n" +
                        $"- Id пользователя: {user.Id}\n" +
                        $"- Имя: {user?.fio}\n" +
                        $"- Email: {user?.Login}",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                if (listSelectedProducts.Count == 0)
                {
                    MessageBox.Show("Корзина пуста! Добавьте товары перед оформлением заказа.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Orders order = new Orders
                {
                    OrderDate = DateTime.Now,
                    CustomerId = existingUser.Id,
                    TotalCost = price,
                    Status = "оформлен"
                };

                DB.Context.Orders.Add(order);
                DB.Context.SaveChanges();

                foreach (var product in listSelectedProducts)
                {
                    OrderItems orderItem = new OrderItems
                    {
                        IdOrder = order.Id,
                        IdProduct = product.Id,
                        Count = (int)product.Count,
                        Price = product.Price
                    };
                    DB.Context.OrderItems.Add(orderItem);
                }
                DB.Context.SaveChanges();

                price = 0;
                listSelectedProducts.Clear();

                MessageBox.Show($"Заказ №{order.Id} успешно оформлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при оформлении заказа: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $"\n\nВнутренняя ошибка: {ex.InnerException.Message}";
                }

                MessageBox.Show(errorMessage, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.OrdersPage(user));
        }
    }
}