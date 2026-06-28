using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IWarehouseExitRepository : IRepository<WarehouseExit>, IUnitOnlyRepository<WarehouseExit>
{
}