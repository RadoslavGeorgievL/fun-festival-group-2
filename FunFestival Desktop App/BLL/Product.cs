using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enums;

namespace Classes
{
    public class Product : PurchasableItem
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public int ProductCategory { get; set; }

        public ProductType Type { get; set; }

        public double ProductVat { get; set; }

        public Product(Guid ProductID, string ProductName, decimal Price, int Quantity, int ProductCategory, ProductType Type, double ProductVat) : base(ProductID)
        {
            this.ProductName = ProductName;
            this.Price = Price;
            this.Quantity = Quantity;
            this.ProductCategory = ProductCategory;
            this.Type = Type;
            this.ProductVat = ProductVat;
        }

        public override string ToString()
        {
            return $"{ProductName} - ${Price:F2} - Qty: {Quantity}";
        }
    }
}