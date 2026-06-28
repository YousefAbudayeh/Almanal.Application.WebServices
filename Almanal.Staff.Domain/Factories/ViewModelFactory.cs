using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models;
using Almanal.Staff.Shared.ViewModels;

namespace Almanal.Staff.Domain.Factories;

internal static class ViewModelFactory
{
    public static StaffProfileViewModel Create(StaffAccount staff)
    {
        return new StaffProfileViewModel
        {
            StaffAccountUid = staff.StaffAccountUid,
            FullName = staff.StaffNameAr,
            EmailAddress = staff.Email,
            EmployeeNumber = staff.StaffNo,
            StaffRoleType = staff.StaffRoleType,
            IsActive = staff.IsActive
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

    public static BrandViewModel Create(BrandMaster brand)
    {
        return new BrandViewModel
        {
            MakerBrandCode = brand.MakerBrandCode,
            MakerBrandNameEn = brand.MakerBrandNameEn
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

    public static AuctionCompanyViewModel Create(AuctionCompany auctionCompany)
    {
        return new AuctionCompanyViewModel
        {
            AuctionCoUid = auctionCompany.AuctionCoUid,
            AuctionCompanyName = auctionCompany.AuctionCoName
        };
    }

    public static FinanceCompanyViewModel Create(FinanceCompany financeCompany)
    {
        return new FinanceCompanyViewModel
        {
            FinanceCoUid = financeCompany.FinanceCoUid,
            FinanceCompanyName = financeCompany.FinanceCoName
        };
    }
}