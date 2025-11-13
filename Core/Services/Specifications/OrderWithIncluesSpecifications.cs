using Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class OrderWithIncluesSpecifications : BaseSpecification<Order,Guid>
    {
        public OrderWithIncluesSpecifications(Guid id):base(o=>o.Id==id)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.orderItems);
            
        }
        public OrderWithIncluesSpecifications(string userEmail): base(o=>o.UserEmail==userEmail)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.orderItems);
            AddOrderBy(o => o.OrderDate );

        }
    }
}
