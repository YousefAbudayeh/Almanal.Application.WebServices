using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class CollectionReceiptRepository : RepositoryBase<CollectionReceipt>, ICollectionReceiptRepository
{
    public CollectionReceiptRepository(AlmanalSqlContext context) : base(context)
    {
    }
}