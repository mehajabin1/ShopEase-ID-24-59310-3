using System;

namespace ShopEase.Models
{
    /// <summary>
    /// Product entity. Validation lives in the property setters (encapsulation),
    /// so a Product can never hold a wrong price, stock or name.
    /// </summary>
    public class Product
    {
        private string name;
        private decimal price;
        private int stock;
        private int minStock;

        public int ProductId { get; set; }
        public int ShopId { get; set; }
        public int CategoryId { get; set; }
        public string Brand { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name is required.");
                if (value.Trim().Length > 100)
                    throw new ArgumentException("Product name can be at most 100 characters.");
                name = value.Trim();
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Price must be greater than 0.");
                price = value;
            }
        }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock cannot be negative.");
                stock = value;
            }
        }

        public int MinStock
        {
            get { return minStock; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Minimum stock cannot be negative.");
                minStock = value;
            }
        }

        // Calculated (read-only) property
        public bool IsLowStock
        {
            get { return Stock < MinStock; }
        }
    }
}
