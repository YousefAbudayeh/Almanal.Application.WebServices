using Almanal.Application.Common.Models;

namespace Almanal.Application.Common.Persistence;

public interface IBrandMasterRepository : IRepository<BrandMaster>, IUnitOnlyRepository<BrandMaster>
{

}