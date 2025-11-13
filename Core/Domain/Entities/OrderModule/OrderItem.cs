using Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.OrderModule
{
    public class OrderItem :BaseEntity<Guid>

    {
        public OrderItem(ProductInOrederItem product, decimal price, int quantity)
        {
            Product = product;
            Price = price;
            Quantity = quantity;
        }
        public OrderItem()
        {
            
        }

        public ProductInOrederItem Product {  get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

    }
}
