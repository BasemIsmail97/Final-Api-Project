using Shared.Dtos.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IOrderService
    {
        Task<OrderResult>GetOrderByIdAsync(Guid id);
        Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail);
        Task<OrderResult> CreateOrderAsync(OrderRequest order, string UserEmail);
         Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync();
    }
}
