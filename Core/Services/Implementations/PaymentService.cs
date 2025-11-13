using AutoMapper;
using Domain.Contracts;
using Domain.Entities.OrderModule;
using Domain.Exceptions.notFoundExceptions;
using Microsoft.Extensions.Configuration;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared.Dtos.BasketModule;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Product = Domain.Entities.ProductModule.Product;

namespace Services.Implementations
{
    public class PaymentService(IConfiguration configuration, IBasketRepository _basketRepository,IUnitOfWorkcs _unitOfWorkcs,IMapper _mapper) : IPaymentServicecs
    {
        public async Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            // الحصول على Stripe API Key
            StripeConfiguration.ApiKey = configuration.GetSection("StripeSettings")["SecretKey"];

            var basket = await _basketRepository.GetBasketAsync(basketId) ?? throw new BasketNotFoundException(basketId);

            // حساب الـ Total
            var shippingPrice = 0m;
            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWorkcs.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value)
                    ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);
                basket.ShippingPrice = deliveryMethod.Price;
                shippingPrice = deliveryMethod.Price;
            }

            // حساب المجموع الكلي
            var total = basket.Items.Sum(i => i.Quantity * i.Price) + shippingPrice;

            var stripeService = new PaymentIntentService();
            PaymentIntent paymentIntent;

            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
               
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = (long)(total * 100), 
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" },
                    Description = $"Order for basket {basketId}",
                    Metadata = new Dictionary<string, string>
            {
                { "basketId", basketId }
            }
                };

                paymentIntent = await stripeService.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)(total * 100) 
                };

                await stripeService.UpdateAsync(basket.PaymentIntentId, options);
            }

            await _basketRepository.CreateOrUpdateBasketAsync(basket);

            return _mapper.Map<BasketDto>(basket);
        }


        public async Task UpdatePyamentStatusAsync(string json, string signtaureheadr)
        {
             string endpointSecret = configuration.GetSection("StripeSettings")["EndPointSecret"];
            
                var stripeEvent = EventUtility.ParseEvent(json,throwOnApiVersionMismatch:false);

                stripeEvent = EventUtility.ConstructEvent(json, signtaureheadr, endpointSecret,throwOnApiVersionMismatch:false);
                var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

                
                if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
                {
                await UpdatePaymentStatusRecivedAsync(paymentIntent.Id);
                  
                }
                else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
                {
                await UpdatePaymentStatusFailedAsync(paymentIntent.Id);

                }
              
                else
                {
                   
                    Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
                }
              
        }

        private async Task UpdatePaymentStatusFailedAsync(string paymentIntentId)
        {
            var orderRebo = _unitOfWorkcs.GetRepository<Order,Guid>();
            var order = await orderRebo.GetByIdAsync(new OrderWithPaymentIntentIdSpecifications(paymentIntentId));
            if (order is not null)
            {
            order.PaymentStatus = OrderPaymentStatus.PaymentFaulted;
                orderRebo.Update(order);
                await _unitOfWorkcs.SaveChangesAsync();
            }

            
        }

        private async Task UpdatePaymentStatusRecivedAsync(string paymentIntentId)
        {
            var orderRebo = _unitOfWorkcs.GetRepository<Order, Guid>();
            var order = await orderRebo.GetByIdAsync(new OrderWithPaymentIntentIdSpecifications(paymentIntentId));
            if (order is not null)
            {
                order.PaymentStatus = OrderPaymentStatus.PaymentRecieved;
                orderRebo.Update(order);
                await _unitOfWorkcs.SaveChangesAsync();
            }


        }
    }
}
