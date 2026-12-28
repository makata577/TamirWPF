using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace TamirWPF
{
    public static class ShoppingCart
    {
        public static List<Product> Items = new List<Product>();
        public static void AddProduct(Product product)
        {
            Items.Add(product);
        }
        public static void RemoveProduct(Product product)
        {
            Items.Remove(product);
        }
        public static decimal GetTotal()
        {
            decimal total = 0;
            foreach (Product product in Items)
                total += product.Price;
            return total;
        }
    }
}
