using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface ICollectionReceiptRepository : IRepository<CollectionReceipt>, IUnitOnlyRepository<CollectionReceipt>
{
}