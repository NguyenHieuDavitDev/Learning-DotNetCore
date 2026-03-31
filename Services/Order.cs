using System.Collections.Generic;
using OrderApp.Models;

namespace OrderApp.Services
{
    public class Order
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public double GetTotal()
        {
            double total = 0;
            foreach (var p in products)
            {
                total += p.GetPrice();
            }
            return total;
        }
    }
}