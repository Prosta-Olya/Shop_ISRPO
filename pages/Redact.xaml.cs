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
    /// Логика взаимодействия для Redact.xaml
    /// </summary>
    public partial class Redact : Page
    {
        Products product;
        public Redact(Products selectedProduct)
        {
            InitializeComponent();

            if (selectedProduct != null)
            {  
                product = selectedProduct;
                this.DataContext = product;

                TitleText.Text = selectedProduct.Title;
                CountText.Text = selectedProduct.Count.ToString();
                PriceText.Text = selectedProduct.Price.ToString();
            }
            else
            {
                MessageBox.Show("Вы не выбрали товар");
                NavigationService.GoBack();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(TitleText.Text) || string.IsNullOrWhiteSpace(CountText.Text) || string.IsNullOrWhiteSpace(PriceText.Text))
            {
                MessageBox.Show("Вы заполнили не все поля");
                return;
            }
            if(long.TryParse(PriceText.Text, out var price) && price > 0) product.Price = price;
            if (long.TryParse(CountText.Text, out var count) && count >= 0) product.Count = count;
            product.Title = TitleText.Text;
            MessageBox.Show("Изменения сохранены");
            NavigationService.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
