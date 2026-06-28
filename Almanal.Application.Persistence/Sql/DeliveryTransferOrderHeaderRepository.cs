using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class DeliveryTransferOrderHeaderRepository : RepositoryBase<DeliveryTransferOrderHeader>, IDeliveryTransferOrderHeaderRepository
{
    public DeliveryTransferOrderHeaderRepository(AlmanalSqlContext context) : base(context)
    {
    }
}