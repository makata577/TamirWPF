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
    /// Interaction logic for HomeControl.xaml
    /// </summary>
    public partial class HomeControl : UserControl
    {
        public HomeControl()
        {
            InitializeComponent();
        }
        public void SetProduct(string description, string price, string imagePath)
        {
            txtDescription.Text = description;
            txtPrice.Text = price;

            imgProduct.Source = new BitmapImage(
                new Uri(imagePath, UriKind.RelativeOrAbsolute));
        }
    }
}
