using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IWarehouseMasterRepository : IRepository<WarehouseMaster>, IUnitOnlyRepository<WarehouseMaster>
{
}