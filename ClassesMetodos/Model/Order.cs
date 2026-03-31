using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Core.Enums.Enums;

namespace Model
{
    public class Order
    {
        #region Properties

        public int Id { get; set; }
        public Customer Customer { get; set; } = new Customer();
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }

        #endregion

        #region Constructors
        public Order()
        {
        }

        public Order(int id, Customer customer, List<OrderItem> orderItems, DateTime orderDate, OrderStatus orderStatus)
        {
            Id = id;
            this.customer = customer;
            OrderItems = orderItems;
            OrderDate = orderDate;
            OrderStatus = orderStatus;
        }
        #endregion
        #region Validation

        public bool Validate()
        {
            if (Customer == null) return false;
            if (OrderItems == null) return false;

            return true;
        }
        #endregion
    }
}
