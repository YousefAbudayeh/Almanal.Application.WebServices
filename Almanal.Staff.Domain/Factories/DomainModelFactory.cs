using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;

namespace Almanal.Staff.Domain.Factories;

internal static class DomainModelFactory
{
    #region Staffs

    public static StaffAccount Create(StaffCreateRequest request)
    {
        return new StaffAccount
        {
            Email = request.Email,
            StaffAccountUid = Generator.CreateV7Guid(),
            StaffNo = Generator.CreateId().ToString(),
            StaffNameAr = request.DisplayName,
            CreatedAt = DateTime.UtcNow,
        };
    }

    public static CustomerAccountPassword CreatePassword(string password, Guid? staffAccountUid = null, Guid? warehouseAccountUid = null)
    {
        var (salt, hash) = PasswordHasher.Generate(password);

        return new CustomerAccountPassword
        {
            PasswordUid = Generator.CreateV7Guid(),
            StaffAccountUid = staffAccountUid,
            WarehouseAccountUid = warehouseAccountUid,
            Password = hash,
            Salt = salt,
            ExpiryDate = DateTime.UtcNow.AddYears(100),
            IsUsed = false
        };
    }

    public static WarehouseUser Create(WarehouseUserCreateRequest request)
    {
        return new WarehouseUser
        {
            WarehouseUserId = Generator.CreateV7Guid(),
            WarehouseUid = request.WarehouseUid,
            StaffNameAr = request.FullName,
            Email = request.EmailAddress,
        };
    }

    public static WarehouseMaster Create(WarehouseCreateRequest request)
    {
        return new WarehouseMaster
        {
            WarehouseUid = Generator.CreateV7Guid(),
            WarehouseName = request.WarehouseName
        };
    }

    public static BrandMaster Create(BrandCreateRequest request)
    {
        return new BrandMaster
        {
            MakerBrandCode = Generator.CreateV7Guid(),
            MakerBrandNameEn = request.MakerBrandNameEn
        };
    }

    public static ProductMaster Create(ProductCreateRequest request)
    {
        return new ProductMaster
        {
            MakerProductCode = Generator.CreateV7Guid(),
            MakerBrandCode = request.MakerBrandCode,
            MakerProductNameEn = request.MakerProductNameEn
        };
    }

    public static FinanceCompany Create(FinanceCompanyCreateRequest request)
    {
        return new FinanceCompany
        {
            FinanceCoUid = Generator.CreateV7Guid(),
            FinanceCoName = request.FinanceCompanyName
        };
    }

    public static AuctionCompany Create(AuctionCompanyCreateRequest request)
    {
        return new AuctionCompany
        {
            AuctionCoUid = Generator.CreateV7Guid(),
            AuctionCoName = request.AuctionCompanyName
        };
    }

    #endregion
}