using System;
using System.Collections.Generic;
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
    /// Interaction logic for ProductsControl.xaml
    /// </summary>
    public partial class ProductsControl : UserControl
    {
        private Product currProduct;
        public Product CurrProduct { get => currProduct; set => currProduct = value; }
        public ProductsControl()
        {
            InitializeComponent();
        }
        public void SetProduct(string description, decimal price, string imagePath)
        {
            currProduct = new Product(description, price, imagePath);
            txtDescription.Text = description;
            txtPrice.Text = "₪" + price.ToString("0.00");
            imgProduct.Source = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute));
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            ShoppingCart.AddProduct(currProduct);
            MessageBox.Show(currProduct.Description + " was added to your cart!");
        }
    }
}
