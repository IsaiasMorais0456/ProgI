using System;
using System.Collections.Generic;
using System.Text;
using Repository.VirtualDatabase;
using Model;

namespace Repository.Seeds
{
    public static class ProductSeeds
    {
        public static void Seed()
        {
            MyData.Products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 999.99, CategoryId = 1 },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99, CategoryId = 1 },
                new Product { Id = 3, Name = "Headphones", Price = 199.99, CategoryId = 2 },
                new Product { Id = 4, Name = "Camera", Price = 299.99, CategoryId = 3 }
            };
        }
    }
}
