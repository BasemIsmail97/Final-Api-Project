using Domain.Entities.IdentityModule;
using Domain.Entities.OrderModule;
using Microsoft.AspNetCore.Identity;
using Presistence.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext,UserManager<User> _userManager,RoleManager<IdentityRole> _roleManager) : IDataSeeding
    {
        public async Task SeedDataAsync()
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();


                if (pendingMigrations.Any())
                {
                   await _dbContext.Database.MigrateAsync();
                }
                #region Brands Seeding
                if (!_dbContext.ProductBrands.Any())
                {
                    var brandsData = File.OpenRead("..\\Infrasructure\\Presistence\\Data\\DataSeed\\brands.json");
                    var brands =await JsonSerializer.DeserializeAsync<List<ProductBrand>>(brandsData);
                    if (brands != null && brands.Any())
                    {
                       await _dbContext.ProductBrands.AddRangeAsync(brands);
                    }

                }
                #endregion
                #region Types Seeding
                if (!_dbContext.ProductTypes.Any())
                {
                    var TypesData = File.OpenRead("..\\Infrasructure\\Presistence\\Data\\DataSeed\\types.json");
                    var Types =await JsonSerializer.DeserializeAsync<List<ProductType>>(TypesData);
                    if (Types != null && Types.Any())
                    {
                       await _dbContext.ProductTypes.AddRangeAsync(Types);
                    }

                }
                #endregion
                #region Products Seeding
                if (!_dbContext.Products.Any())
                {

                    var ProductsData = File.OpenRead("..\\Infrasructure\\Presistence\\Data\\DataSeed\\products.json");
                    var Products =await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                    if (Products != null && Products.Any())
                    {
                       await _dbContext.Products.AddRangeAsync(Products);
                    }

                }
                if (!_dbContext.DeliveryMethods.Any())
                {

                    var DeliveryMethodesData = File.OpenRead("..\\Infrasructure\\Presistence\\Data\\DataSeed\\delivery.json");
                    var DeliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryMethodesData);
                    if (DeliveryMethods != null && DeliveryMethods.Any())
                    {
                        await _dbContext.DeliveryMethods.AddRangeAsync(DeliveryMethods);
                    }

                }
                #endregion
                await _dbContext.SaveChangesAsync();


            }
            catch (Exception ex)
            {
            }
        }

        public async Task SeedIdentityDataAsync()
        {
            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new IdentityRole("Admain"));
                await _roleManager.CreateAsync(new IdentityRole("SuperAdmain"));
            }
            if (!_userManager.Users.Any())
            {
                var AdminUser = new User()
                {
                    DisplayName ="Ahmed ali",
                    UserName = "AhmedAli",
                    Email="Ahmed_Ali@gmail.com",
                    PhoneNumber ="01124598746"
                    
                };
                var SuperAdminUser = new User()
                {
                    DisplayName = "Mohamed Mahmoud",
                    UserName = "MohamedMahmoud",
                    Email = "Mohamed_Mahmoud@gmail.com",
                    PhoneNumber = "01124592746"

                };
                await _userManager.CreateAsync(AdminUser,"Abc&&123");
                await _userManager.CreateAsync(SuperAdminUser,"Abc&&123");

                await _userManager.AddToRoleAsync(AdminUser, "Admain");
                await _userManager.AddToRoleAsync(SuperAdminUser, "SuperAdmain");
            }
           
        }
    }
}
