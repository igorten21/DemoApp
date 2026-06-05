using System;
using Avalonia.Media;

namespace DemoApp.Models
{
    public class Product
    {
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Unit { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string ImagePath { get; set; } = string.Empty;

        public decimal ActualPrice => Price - (Price * (Discount / 100));
        public bool HasDiscount => Discount > 0;

        public IBrush RowBackground
        {
            get
            {
                if (StockQuantity == 0) return Brushes.LightBlue;
                if (Discount > 25) return new SolidColorBrush(Color.Parse("#23E1EF"));
                return Brushes.Transparent;
            }
        }
    }
}