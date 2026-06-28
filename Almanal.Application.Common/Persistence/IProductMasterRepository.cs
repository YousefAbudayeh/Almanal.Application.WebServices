using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IProductMasterRepository : IRepository<ProductMaster>, IUnitOnlyRepository<ProductMaster>
{
}