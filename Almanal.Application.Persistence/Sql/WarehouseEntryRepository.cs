using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class WarehouseEntryRepository : RepositoryBase<WarehouseEntry>, IWarehouseEntryRepository
{
    public WarehouseEntryRepository(AlmanalSqlContext context) : base(context)
    {
    }
}