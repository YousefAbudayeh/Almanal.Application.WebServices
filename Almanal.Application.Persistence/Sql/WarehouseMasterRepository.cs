using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class WarehouseMasterRepository : RepositoryBase<WarehouseMaster>, IWarehouseMasterRepository
{
    public WarehouseMasterRepository(AlmanalSqlContext context)
        : base(context)
    {
    }
}