namespace Almanal.Application.Persistence.Sql;

using Almanal.Application.Common.Models;
using Almanal.Application.Common.Models.Admin;
using Almanal.Application.Common.Models.Auctions.Models;
using Almanal.Application.Common.Models.Fees.Models;
using Microsoft.EntityFrameworkCore;

public sealed class AlmanalSqlContext : DbContext
{
    public AlmanalSqlContext(DbContextOptions<AlmanalSqlContext> options)
        : base(options)
    {
    }

    #region Personal

    public DbSet<BrandMaster> BrandMasters => Set<BrandMaster>();

    public DbSet<ProductMaster> ProductMasters => Set<ProductMaster>();

    public DbSet<CustomerAccountEstablishment> CustomerAccountEstablishments => Set<CustomerAccountEstablishment>();

    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();

    public DbSet<CustomerAccountPassword> CustomerAccountPasswords => Set<CustomerAccountPassword>();

    public DbSet<StaffAccount> StaffAccounts => Set<StaffAccount>();

    public DbSet<WarehouseUser> WarehouseUsers => Set<WarehouseUser>();

    public DbSet<FinanceCompany> FinanceCompanies => Set<FinanceCompany>();

    public DbSet<AuctionCompany> AuctionCompanies => Set<AuctionCompany>();

    public DbSet<WarehouseMaster> WarehouseMasters => Set<WarehouseMaster>();

    public DbSet<VehicleInCustody> VehicleInCustody => Set<VehicleInCustody>();

    public DbSet<WarehouseEntry> WarehouseEntries => Set<WarehouseEntry>();

    public DbSet<WarehouseExit> WarehouseExits => Set<WarehouseExit>();

    public DbSet<DeliveryTransferOrderHeader> DeliveryTransferOrderHeaders => Set<DeliveryTransferOrderHeader>();

    public DbSet<DeliveryTransferOrderDetail> DeliveryTransferOrderDetails => Set<DeliveryTransferOrderDetail>();

    public DbSet<InvoicingTransaction> InvoicingTransactions => Set<InvoicingTransaction>();

    public DbSet<AuctionCoVehiclePurchaseRequest> AuctionCoVehiclePurchaseRequests => Set<AuctionCoVehiclePurchaseRequest>();

    public DbSet<DuesAndFeesRequest> DuesAndFeesRequests => Set<DuesAndFeesRequest>();

    public DbSet<DuesAndFeesCalculation> DuesAndFeesCalculations => Set<DuesAndFeesCalculation>();

    public DbSet<CollectionReceipt> CollectionReceipts => Set<CollectionReceipt>();

    public DbSet<HandoverLetter> HandoverLetters => Set<HandoverLetter>();

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
}