using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class DeliveryTransferOrderDetailRepository : RepositoryBase<DeliveryTransferOrderDetail>, IDeliveryTransferOrderDetailRepository
{
    public DeliveryTransferOrderDetailRepository(AlmanalSqlContext context) : base(context)
    {

    }
}