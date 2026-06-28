using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models;
using Almanal.Application.Common.ViewModels;

namespace Almanal.Application.Common.Factories;

public static class ModelFactory
{
    public static VehicleInCustody Create(AddVehicleRequest request, CustomerAccount customer)
    {
        return new VehicleInCustody
        {
            CaseId = Generator.CreateV7Guid(),
            CustomerAccountUid = customer.CustomerAccountUid,

            MakerProductCode = request.ProductId,

            CurrentWarehouseUid = request.CurrentWarehouseId,
            FinanceCoUid = request.FinanceCompanyId,
            AuctionCoUid = request.AuctionCompanyId,

            IsReturnedToLessee = false,
            IsPurchasedByAuctionCo = false
        };
    }

    public static WarehouseEntry Create(Guid caseId, AddWarehouseEntryRequest request)
    {
        return new WarehouseEntry
        {
            EntryId = Generator.CreateV7Guid(),
            CaseId = caseId,
            WarehouseUid = request.WarehouseUid,
            EnteredAt = request.EntryDate
        };
    }

    public static WarehouseExit Create(Guid caseId, AddWarehouseExitRequest request)
    {
        return new WarehouseExit
        {
            ExitId = Generator.CreateV7Guid(),
            CaseId = caseId,
            WarehouseUid = request.WarehouseUid,
            ExitedAt = request.ExitDate
        };
    }
}