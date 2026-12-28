using System;
using System.Collections.Generic;
using System.Text;

namespace TamirWPF
{
    public class Product
    {
        private string description;
        private decimal price;
        private string imagePath;
        public Product(string description, decimal price, string imagePath)
        {
            this.description = description;
            this.price = price;
            this.imagePath = imagePath;
        }
        public string Description { get => description; set => description = value; }
        public decimal Price { get => price; set => price = value; }
        public string ImagePath { get => imagePath; set => imagePath = value; }
    }
}
