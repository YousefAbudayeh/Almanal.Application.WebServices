using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class WarehouseExitRepository : RepositoryBase<WarehouseExit>, IWarehouseExitRepository
{
    public WarehouseExitRepository(AlmanalSqlContext context) : base(context)
    {
    }
}