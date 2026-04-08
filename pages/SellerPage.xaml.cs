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
    /// Логика взаимодействия для SellerPage.xaml
    /// </summary>
    public partial class SellerPage : Page
    {
        public SellerPage()
        {
            InitializeComponent();
            this.Loaded += SellerPage_Loaded;
            ProductGrid.ItemsSource = DB.Context.Products.ToList();
            categoryFilter.ItemsSource = DB.Context.Category.ToList();
        }

        private void SellerPage_Loaded(object sender, RoutedEventArgs e)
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
            NavigationService.Navigate(new pages.Add());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductGrid.SelectedItem as Products;
            if (selectedProduct != null)
            {
                NavigationService.Navigate(new pages.Redact(selectedProduct));
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductGrid.SelectedItem as Products;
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
                    DB.Context.Products.Remove(selectedProduct);
                    DB.Context.SaveChanges();
                    RefreshProductList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.AllOrdersUsers());
        }
    }
}
