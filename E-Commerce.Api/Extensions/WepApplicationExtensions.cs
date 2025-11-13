using Domain.Contracts;
using E_Commerce.Api.MiddleWares;
using System.Diagnostics.Metrics;

namespace E_Commerce.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
             
            using var scope = app.Services.CreateScope();
            var dataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await dataSeeding.SeedDataAsync();
            await dataSeeding.SeedIdentityDataAsync();
            return app;
        }

        public static WebApplication UseExceptionHandlingMiddleWares(this WebApplication app)
        {
            app.UseMiddleware<GlobalExceptionHandlingMiddleWare>();
            return app;
        }
        public static WebApplication UseSwaggerMiddelWares(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            return app;
        }

    }
}
