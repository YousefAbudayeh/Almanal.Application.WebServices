using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class VehicleInCustodyRepository : RepositoryBase<VehicleInCustody>, IVehicleInCustodyRepository
{
    public VehicleInCustodyRepository(AlmanalSqlContext context) : base(context)
    {
    }
}