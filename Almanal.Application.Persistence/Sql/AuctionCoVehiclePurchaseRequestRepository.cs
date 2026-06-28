using Almanal.Application.Common.Models.Auctions.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class AuctionCoVehiclePurchaseRequestRepository : RepositoryBase<AuctionCoVehiclePurchaseRequest>, IAuctionCoVehiclePurchaseRequestRepository
{
    public AuctionCoVehiclePurchaseRequestRepository(AlmanalSqlContext context) : base(context)
    {
    }
}