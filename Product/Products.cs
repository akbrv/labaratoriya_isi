using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product
{
    public class Product
    {
        public DateTime ExpiryDate {  get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }

        public Product(string name, double price, string category, DateTime expirydate) {
            Name = name;
            Price = price;
            Category = category;
            ExpiryDate = expirydate;
                    
        }

        public void GetData() {
            Console.WriteLine($"Mehsul {Name}, | Kateqoriya: {Category}, Qiymet: {Price}, Istifade Tarixi | {ExpiryDate}");
        }

        public bool Isexpired() {
            return DateTime.Now > ExpiryDate;
        
        }
    }
}
