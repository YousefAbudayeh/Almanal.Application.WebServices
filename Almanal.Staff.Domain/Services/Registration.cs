using Almanal.Staff.Domain.Services.Accounts;
using Almanal.Staff.Domain.Services.Brands;
using Almanal.Staff.Domain.Services.FinanceCompanies;
using Almanal.Staff.Domain.Services.Products;
using Almanal.Staff.Domain.Services.Users;
using Almanal.Staff.Domain.Services.Warehouses;
using Almanal.Staff.Domain.Services.WarehouseUsers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnyxClinic.Admin.Domain.Services.V1.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services;

public static class Registration
{
    public static void AddAppDomainServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IStaffUsersService, StaffUsersService>();
        services.AddScoped<IWarehousesService, WarehousesService>();
        services.AddScoped<IWarehouseUserService, WarehouseUserService>();
        services.AddScoped<IBrandsService, BrandsService>();
        services.AddScoped<IProductsService, ProductsService>();
        services.AddScoped<IAuctionCompaniesService, AuctionCompaniesService>();
        services.AddScoped<IFinanceCompaniesService, FinanceCompaniesService>();
    }
}