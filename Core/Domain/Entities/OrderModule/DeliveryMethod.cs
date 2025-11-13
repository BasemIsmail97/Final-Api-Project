using Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.OrderModule
{
    public class DeliveryMethod : BaseEntity<int>
    {
        public DeliveryMethod(string shortName, string description, decimal price, string deliveryTime)
        {
            ShortName = shortName;
            Description = description;
            Price = price;
            DeliveryTime = deliveryTime;
        }
        public DeliveryMethod()
        {
            
        }

        public string ShortName { get; set; } = string.Empty;
        public string Description { get; set; }  =string.Empty;
        public decimal Price { get; set; }
        public string DeliveryTime { get; set; } = string.Empty;

    }
}
