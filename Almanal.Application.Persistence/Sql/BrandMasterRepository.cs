using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

namespace Almanal.Application.Persistence.Sql.Branding;

internal sealed class BrandMasterRepository : RepositoryBase<BrandMaster>, IBrandMasterRepository
{
    public BrandMasterRepository(AlmanalSqlContext context) : base(context)
    {

    }
}