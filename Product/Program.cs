using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> productList = new List<Product>();
            Product P1 = new Product("Sud", 2.50, "Sud Mehsullari", new DateTime(2026, 05, 10));
            Product P2 = new Product("Qatiq", 1.80, "Sud Mehsullari", new DateTime(2026, 04, 08));
            Product P3 = new Product("Corek", 0.65, "Un memulatlari", new DateTime(2026, 04, 20));

            productList.Add(P1);
            productList.Add(P2);
            productList.Add(P3);

            Console.WriteLine("---Butun Mehsullar---");
            foreach (Product p in productList) { p.GetData(); }

            CheckIfProductExists(productList, P1);

            Console.WriteLine("\n--- Filtirasiya: Sud Mehsullari ---");
            List<Product> dairuProducts = FilterByCategory(productList, "Sud Mehsullari");
            foreach (Product p in dairuProducts) { p.GetData(); }

            RemoveExpiredProducts(productList);

            Console.WriteLine("\n--- Silinmeden sonrac qalan mehsullar ---");
            foreach (Product p in dairuProducts) p.GetData();

        }

        static void CheckIfProductExists(List<Product> list, Product targetProduct) { 
            bool exists = list.Contains(targetProduct);
            Console.WriteLine($"\n'{targetProduct.Name}' siyahıda varmı? : {(exists ? "Bəli" : "Xeyr")}");

        }
        static List<Product> FilterByCategory(List<Product> list, string categoryName)
        {

            return list.Where(p => p.Category.Equals(categoryName, StringComparison.OrdinalIgnoreCase)).ToList();


        }

        static void RemoveExpiredProducts(List<Product> list)
        {
            int removedCount = list.RemoveAll(p => p.Isexpired());
            Console.WriteLine($"\nSistem: {removedCount} ədəd vaxtı keçmiş məhsul silindi.");


        }
    }
}
