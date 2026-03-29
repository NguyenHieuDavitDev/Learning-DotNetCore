using System;
using OrderApp.Models;
using OrderApp.Services;

namespace OrderApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order();

            Product p1 = new NormalProduct("Laptop", 1000);
            Product p2 = new DiscountProduct("Phone", 500, 10);

            order.AddProduct(p1);
            order.AddProduct(p2);

            Console.WriteLine("Total: " + order.GetTotal());
        }
    }
}