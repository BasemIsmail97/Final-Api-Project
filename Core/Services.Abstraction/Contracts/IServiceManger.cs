using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IServiceManger
    {
        IProductService ProductService { get; }
        IBasketService BasketService { get; }
        IAuthenticationServices AuthenticationService {get;}
        IOrderService OrderService { get; }
        IPaymentServicecs paymentSerivcecs { get; }
        ICacheService CacheService { get; }
    }
}
