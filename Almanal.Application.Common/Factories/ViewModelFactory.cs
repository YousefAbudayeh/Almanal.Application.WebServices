using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models;
using Almanal.Application.Common.ViewModels;

namespace Almanal.Application.Common.Factories;

public static class ViewModelFactory
{
    public static UserProfileViewModel Create(CustomerAccount customer)
    {
        return new UserProfileViewModel
        {
            CustomerAccountUid = customer.CustomerAccountUid,
            CustomerId = customer.CustomerId,
            Name = customer.Establishment.EstablishmentNameEn,
            Phone = customer.PhoneNumber,
            EstablishmentUid = customer.CustomerEstUid,
        };
    }

    public static ICollection<VehicleListViewModel> Create(ICollection<VehicleInCustody> vehicles)
    {
        return vehicles.Select(v => new VehicleListViewModel
            {
                CaseId = v.CaseId,
                Brand = v.Product.Brand.MakerBrandNameEn,
                Product = v.Product.MakerProductNameEn,
                Warehouse = v.CurrentWarehouse.WarehouseName,
                FinanceCompany = v.FinanceCompany?.FinanceCoName ?? "",
                IsReturnedToLessee = v.IsReturnedToLessee,
                IsPurchasedByAuctionCo = v.IsPurchasedByAuctionCo
            }).ToList();
    }

    public static VehicleDetailsViewModel Create(VehicleInCustody vehicle, WarehouseEntry? entry, WarehouseExit? exit)
    {
        return new VehicleDetailsViewModel
        {
            CaseId = vehicle.CaseId,

            Brand = vehicle.Product.Brand.MakerBrandNameEn,

            Product = vehicle.Product.MakerProductNameEn,

            Warehouse = vehicle.CurrentWarehouse.WarehouseName,

            FinanceCompany = vehicle.FinanceCompany?.FinanceCoName ?? string.Empty,

            AuctionCompany = vehicle.AuctionCompany?.AuctionCoName ?? string.Empty,

            IsReturnedToLessee = vehicle.IsReturnedToLessee,

            IsPurchasedByAuctionCo = vehicle.IsPurchasedByAuctionCo,

            WarehouseEntryDate = entry?.EnteredAt,

            WarehouseExitDate = exit?.ExitedAt
        };
    }

    public static WarehouseEntryViewModel Create(WarehouseEntry entry)
    {
        return new WarehouseEntryViewModel
        {
            EntryId = entry.EntryId,
            CaseId = entry.CaseId,
            WarehouseUid = entry.WarehouseUid,
            WarehouseName = entry.Warehouse.WarehouseName,
            DeliveryOrderUid = entry.DeliveryOrderUid,
            DriverId = entry.DriverId,
            DriverName = entry.DriverName
        };
    }

    public static WarehouseExitViewModel Create(WarehouseExit exit)
    {
        return new WarehouseExitViewModel
        {
            ExitId = exit.ExitId,
            CaseId = exit.CaseId,
            WarehouseUid = exit.WarehouseUid,
            WarehouseName = exit.Warehouse.WarehouseName,
            DeliveryOrderUid = exit.DeliveryOrderUid,
            ReceiverName = exit.ReceiverName,
            ReceiverId = exit.ReceiverId
        };
    }

    public static BrandViewModel Create(BrandMaster brand)
    {
        return new BrandViewModel
        {
            MakerBrandCode = brand.MakerBrandCode,
            MakerBrandNameEn = brand.MakerBrandNameEn
        };
    }

    public static AuctionCompanyViewModel Create(AuctionCompany auctionCompany)
    {
        return new AuctionCompanyViewModel
        {
            AuctionCoUid = auctionCompany.AuctionCoUid,
            AuctionCoCr = auctionCompany.AuctionCoCr,
            AuctionCoName = auctionCompany.AuctionCoName
        };
    }

    public static FinanceCompanyViewModel Create(FinanceCompany financeCompany)
    {
        return new FinanceCompanyViewModel
        {
            FinanceCoUid = financeCompany.FinanceCoUid,
            FinanceCoCr = financeCompany.FinanceCoCr,
            FinanceCoName = financeCompany.FinanceCoName
        };
    }

    public static ProductViewModel Create(ProductMaster product)
    {
        return new ProductViewModel
        {
            MakerProductCode = product.MakerProductCode,
            MakerBrandCode = product.MakerBrandCode,
            MakerBrandNameEn = product.Brand.MakerBrandNameEn,
            MakerProductNameEn = product.MakerProductNameEn
        };
    }

    public static WarehouseViewModel Create(WarehouseMaster warehouse)
    {
        return new WarehouseViewModel
        {
            WarehouseUid = warehouse.WarehouseUid,
            WarehouseName = warehouse.WarehouseName
        };
    }
}