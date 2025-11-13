using AutoMapper;
using Domain.Contracts;
using Domain.Entities.IdentityModule;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Domain.Exceptions.notFoundExceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared.Dtos.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingAddress = Domain.Entities.OrderModule.Address;


namespace Services.Implementations
{
    public class OrderService(IMapper _mapper,IBasketRepository _basketRepository ,IUnitOfWorkcs _unitOfWorkcs) : IOrderService
    {
        public async Task<OrderResult> CreateOrderAsync(OrderRequest order, string UserEmail) 
        {
            var address = _mapper.Map<ShippingAddress>(order.ShipToAddress);
            var basket = await _basketRepository.GetBasketAsync(order.BasketId)??throw new BasketNotFoundException(order.BasketId);
            var OrderItems = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWorkcs.GetRepository<Product, int>().GetByIdAsync(item.Id)??throw new ProductNotFoundException(item.Id);
                OrderItems.Add(new OrderItem(new ProductInOrederItem(product.Name, product.Id, product.PictureUrl), product.Price, item.Quantity));
                   
            }
            var orderRepo = _unitOfWorkcs.GetRepository<Order,Guid>();
            var deliveryMethod = await _unitOfWorkcs.GetRepository<DeliveryMethod, int>().GetByIdAsync(order.DeliveryMethodId) ?? throw new DeliveryMethodNotFoundException(order.DeliveryMethodId) ;
            var OrderExist = await orderRepo.GetByIdAsync(new OrderWithPaymentIntentIdSpecifications(basket.PaymentIntentId));
            if (OrderExist != null)
            {
                 orderRepo.Delete(OrderExist);
            }
            var subTotal = OrderItems.Sum(o => o.Price * o.Quantity);
            var OrderToCreate = new Order()
            {
                UserEmail = UserEmail,
                DeliveryMethod = deliveryMethod,
                Subtotal = subTotal,
                orderItems = OrderItems,
                shippingAddress = address,
                PaymentIntentId = basket.PaymentIntentId
            };
            await orderRepo.AddAsync(OrderToCreate);
            await _unitOfWorkcs.SaveChangesAsync();
            return _mapper.Map<OrderResult>(OrderToCreate);
            
        }

        public async Task<IEnumerable< DeliveryMethodResult>> GetDeliveryMethodsAsync()
        {
            var DeliveryMethod = await _unitOfWorkcs.GetRepository<DeliveryMethod,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodResult>>(DeliveryMethod);
        }
        public async Task<OrderResult> GetOrderByIdAsync(Guid id)
        {
            
            var Order = await _unitOfWorkcs.GetRepository<Order, Guid>().GetByIdAsync(new OrderWithIncluesSpecifications(id));
            if (Order is null) throw new OrderNotFoundException(id);
            return _mapper.Map<OrderResult>(Order);
        }

        public async Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail)
        {
            var orders = await _unitOfWorkcs.GetRepository<Order, Guid>().GetAllAsync(new OrderWithIncluesSpecifications(userEmail));
            return _mapper.Map<IEnumerable<OrderResult>>(orders);
        }
    }
}
