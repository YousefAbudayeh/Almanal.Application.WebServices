using Almanal.Application.Common.Identity;
using Almanal.Application.Domain.Services.AuctionCompanies;
using Almanal.Application.Domain.Services.Brands;
using Almanal.Application.Domain.Services.FinanceCompanies;
using Almanal.Application.Domain.Services.Products;
using Almanal.Application.Domain.Services.Users;
using Almanal.Application.Domain.Services.Vehicles;
using Almanal.Application.Domain.Services.Warehouses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Almanal.Application.Domain.Services;

public static class Registration
{
    public static void AddCustomerDomainServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAuctionCompaniesService, AuctionCompaniesService>();
        services.AddScoped<IAuctionCompaniesService, AuctionCompaniesService>();
        services.AddScoped<IFinanceCompaniesService, FinanceCompaniesService>();
        services.AddScoped<IProductsService, ProductsService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IVehiclesService, VehiclesService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<QueryHelper>();
    }
}