using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;
using Shared.Common;

namespace E_Commerce.Api.Extensions
{
    public static class CoreServicesExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services,IConfiguration configuration)
        {
           services.AddAutoMapper(cfg => { }, typeof(AssemplyReference).Assembly);
            services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
            services.AddScoped<IServiceManger, ServiceMangerWithFactoryDelegate>();
            #region Product Service
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<Func<IProductService>>(provider =>

            () => provider.GetRequiredService<IProductService>()

            ); 
            #endregion
            #region Basket Service
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<Func<IBasketService>>(provider =>

                () => provider.GetRequiredService<IBasketService>()

                );
            #endregion
            #region Authentication Service
            services.AddScoped<IAuthenticationServices, AuthenticationService>();
            services.AddScoped<Func<IAuthenticationServices>>(provider =>

            () => provider.GetRequiredService<IAuthenticationServices>()

            );
            #endregion
            #region Order Service
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<Func<IOrderService>>(provider =>

            () => provider.GetRequiredService<IOrderService>()

            ); 
            #endregion
            #region Payment Service
            services.AddScoped<IPaymentServicecs, PaymentService>();
            services.AddScoped<Func<IPaymentServicecs>>(provider =>

            () => provider.GetRequiredService<IPaymentServicecs>()

            );
            #endregion
            #region Cache Service
            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<Func<ICacheService>>(provider =>

            () => provider.GetRequiredService<ICacheService>()

            );

            #endregion
            return services;

        }
    }
}
