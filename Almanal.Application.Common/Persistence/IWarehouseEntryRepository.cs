using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IWarehouseEntryRepository : IRepository<WarehouseEntry>, IUnitOnlyRepository<WarehouseEntry>
{
}