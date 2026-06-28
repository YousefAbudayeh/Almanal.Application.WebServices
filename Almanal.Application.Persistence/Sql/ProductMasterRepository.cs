using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class ProductMasterRepository : RepositoryBase<ProductMaster>, IProductMasterRepository
{
    public ProductMasterRepository(AlmanalSqlContext context) : base(context)
    {
    }
}