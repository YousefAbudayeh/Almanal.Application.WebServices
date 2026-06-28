namespace Almanal.Application.Persistence;

using Almanal.Application.Common.Persistence;
using Almanal.Application.Persistence.Models;
using Almanal.Application.Persistence.Sql;
using Almanal.Application.Persistence.Sql.Branding;
using Medallion.Threading;
using Medallion.Threading.Postgres;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class Registration
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Branding
        services.AddScoped<IBrandMasterRepository, BrandMasterRepository>();
        services.AddScoped<IProductMasterRepository, ProductMasterRepository>();

        // Customers
        services.AddScoped<ICustomerAccountEstablishmentRepository, CustomerAccountEstablishmentRepository>();
        services.AddScoped<ICustomerAccountRepository, CustomerAccountRepository>();
        services.AddScoped<ICustomerAccountPasswordRepository, CustomerAccountPasswordRepository>();

        // Staff
        services.AddScoped<IStaffAccountRepository, StaffAccountRepository>();
        services.AddScoped<IWarehouseUserRepository, WarehouseUserRepository>();

        // Partners
        services.AddScoped<IFinanceCompanyRepository, FinanceCompanyRepository>();
        services.AddScoped<IAuctionCompanyRepository, AuctionCompanyRepository>();

        // Warehouses
        services.AddScoped<IWarehouseMasterRepository, WarehouseMasterRepository>();
        services.AddScoped<IWarehouseEntryRepository, WarehouseEntryRepository>();
        services.AddScoped<IWarehouseExitRepository, WarehouseExitRepository>();

        // Vehicles
        services.AddScoped<IVehicleInCustodyRepository, VehicleInCustodyRepository>();

        // Delivery Orders
        services.AddScoped<IDeliveryTransferOrderHeaderRepository, DeliveryTransferOrderHeaderRepository>();
        services.AddScoped<IDeliveryTransferOrderDetailRepository, DeliveryTransferOrderDetailRepository>();

        // Invoicing
        services.AddScoped<IInvoicingTransactionRepository, InvoicingTransactionRepository>();

        // Auction Purchase Requests
        services.AddScoped<IAuctionCoVehiclePurchaseRequestRepository, AuctionCoVehiclePurchaseRequestRepository>();

        // Dues & Fees
        services.AddScoped<IDuesAndFeesRequestRepository, DuesAndFeesRequestRepository>();
        services.AddScoped<IDuesAndFeesCalculationRepository, DuesAndFeesCalculationRepository>();

        // Documents
        services.AddScoped<ICollectionReceiptRepository, CollectionReceiptRepository>();
        services.AddScoped<IHandoverLetterRepository, HandoverLetterRepository>();


        var settings = configuration.GetSection("Sql").Get<SqlSettings>();

        services.AddSingleton(settings);

        services.AddDbContext<AlmanalSqlContext>(options => options.UseNpgsql(settings.DefaultConnection).UseCamelCaseNamingConvention());

        // https://github.com/madelson/DistributedLock#providers
        services.AddSingleton<IDistributedLockProvider>(_ => new PostgresDistributedSynchronizationProvider(settings.DefaultConnection));
        //services.AddSingleton<ISynchLockProvider, SqlDistributedLockProvider>();
    }

    public static void AddAdminPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Customers
        services.AddScoped<ICustomerAccountPasswordRepository, CustomerAccountPasswordRepository>();

        // Staff
        services.AddScoped<IStaffAccountRepository, StaffAccountRepository>();

        var settings = configuration.GetSection("Sql").Get<SqlSettings>();

        services.AddSingleton(settings);

        services.AddDbContext<AlmanalSqlContext>(options => options.UseNpgsql(settings.DefaultConnection).UseCamelCaseNamingConvention());
    }
}