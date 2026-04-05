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
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        Products product;
        public Add()
        {
            InitializeComponent();
            product = new Products();
            this.DataContext = product;
            CategoryText.ItemsSource = DB.Context.Category.ToList();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleText.Text) || string.IsNullOrWhiteSpace(CountText.Text) || string.IsNullOrWhiteSpace(PriceText.Text) || CategoryText.SelectedItem == null)
            {
                MessageBox.Show("Вы заполнили не все поля");
                return;
            }
            if (long.TryParse(PriceText.Text, out var price) && price > 0) product.Price = price;
            if (long.TryParse(CountText.Text, out var count) && count >= 0) product.Count = count;
            product.Title = TitleText.Text;

            if (product.IdCategory >= 0)
            {
                DB.Context.Products.Add(product);
                DB.Context.SaveChanges();

                MessageBox.Show("Товар добавлен");
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Вы заполнили не все данные");
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CategoryText_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCategory = CategoryText.SelectedItem as Category;
            if (selectedCategory != null)
            {
                product.IdCategory = selectedCategory.Id;
            }
        }
    }
}
