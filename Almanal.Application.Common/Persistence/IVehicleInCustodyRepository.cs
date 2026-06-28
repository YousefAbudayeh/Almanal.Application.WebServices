using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IVehicleInCustodyRepository : IRepository<VehicleInCustody>, IUnitOnlyRepository<VehicleInCustody>
{
}