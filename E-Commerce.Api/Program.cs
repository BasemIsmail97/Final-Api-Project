
using Domain.Contracts;
using E_Commerce.Api.Extensions;
using E_Commerce.Api.Factories;
using E_Commerce.Api.MiddleWares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Repositories;
using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;
using System.Threading.Tasks;

namespace E_Commerce.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region DI Containar
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddWepServices(builder.Configuration);
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddCoreServices(builder.Configuration);
            #endregion

            #region PipeLine -MiddelWares
            var app = builder.Build();
            await app.SeedDatabaseAsync();
            app.UseExceptionHandlingMiddleWares();
            if (app.Environment.IsDevelopment()) app.UseSwaggerMiddelWares();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("CorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run(); 
            #endregion
        }
    }
}
