using Services.Abstraction.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class ServiceMangerWithFactoryDelegate(Func<IProductService> _PrpductFactory, Func<IBasketService> _BasketFactory, Func<IAuthenticationServices> _AuthenticationFactory,
        Func<IOrderService> _OrderFactory, Func<IPaymentServicecs> _PaymentFactory,Func<ICacheService>_CacheFactory) : IServiceManger
    {
        public IProductService ProductService => _PrpductFactory.Invoke();

        public IBasketService BasketService => _BasketFactory.Invoke();

        public IAuthenticationServices AuthenticationService => _AuthenticationFactory.Invoke();

        public IOrderService OrderService => _OrderFactory.Invoke();

        public IPaymentServicecs paymentSerivcecs => _PaymentFactory.Invoke();

        public ICacheService CacheService => _CacheFactory.Invoke();
    }
}
