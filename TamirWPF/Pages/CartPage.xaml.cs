using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TamirWPF.Pages
{
    /// <summary>
    /// Interaction logic for CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            UpdateCart();
        }
        private void UpdateCart()
        {
            CartList.ItemsSource = null;
            CartList.ItemsSource = ShoppingCart.Items;
            txtTotal.Text = "₪" + ShoppingCart.GetTotal().ToString("0.00");
        }
        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            Product product = (sender as Button).Tag as Product;
            if (product != null)
            {
                ShoppingCart.RemoveProduct(product);
                UpdateCart();
            }
        }
        private void BtnProfile(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack(); 
        }
    }
}
