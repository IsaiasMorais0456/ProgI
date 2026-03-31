using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Model
{
    public class OrderItem
    {
        #region
        public int Id{ get; set; }
        public Product Product { get; set; } = new Product();
        public float Quantity { get; set; }
        public double SalePrice { get; set; }
        public double TotalPrice { get; set; }
        #endregion

        #region Constructors
        public OrderItem()
        {
        }
        public OrderItem(int id, Product product, float quantity, double salePrice, double totalPrice)
        {
            Id = id;
            Product = product;
            Quantity = quantity;
            SalePrice = salePrice;
            TotalPrice = totalPrice;
        }
        #endregion

        #region Validation

        public bool Validate()
        {
            if (Product == null ) return false;
            if (SalePrice <= 0) return false;

            return true;
        }
        #endregion
    }
}
