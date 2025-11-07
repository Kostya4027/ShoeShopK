using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Models
{
    public class Product
    {
        public string ProductID { get; set; } // Артикул
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int CategoryID { get; set; }
        public int ManufacturerID { get; set; }
        public int SupplierID { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal Price { get; set; }
        public byte CurrentDiscount { get; set; }
        public int QuantityInStock { get; set; }
        public string ImagePath { get; set; }
    }
}
