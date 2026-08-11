using System;
using System.Collections.Generic;
using System.Text;
using Model;
using Repository.VirtualDatabase;

namespace Repository
{
    public class ProductRepository : BaseRepository<Product>
    {
        public void Create(Product Product)
        {
            Product.Id = GetNextId(Product);
            MyData.Products.Add(Product);
        }

        public void Delete(Product Product)
        {
            MyData.Products.Remove(Product);
        }

        public void Update(Product Product)
        {
            var _Product = GetById(Product.Id);

            _Product.Name = Product.Name;
            _Product.Price = Product.Price;
            _Product.CategoryId = Product.CategoryId;
            _Product.Category = Product.Category;
        }

        public Product GetById(int id)
        {
            var Product =
                MyData.Products
                    .FirstOrDefault(x => x.Id == id);
            if (Product is null) return null!;
            return Product;
        }

        public List<Product> GetByName(string name)
        {
            List<Product> Products = [];
            foreach (var c in MyData.Products)
            {
                if (c.Name.ToLower().Contains(name.ToLower()))
                {
                    Products.Add(c);
                }
            }
            return Products;
        }

        public List<Product> GetByCategoryId(int categoryId)
        {
            List<Product> Products = [];
            foreach (var c in MyData.Products)
            {
                if (c.CategoryId == categoryId)
                {
                    Products.Add(c);
                }
            }
            return Products;
        }

        public List<Product> GetAll()
        {
            return MyData.Products;
        }
    }
}
