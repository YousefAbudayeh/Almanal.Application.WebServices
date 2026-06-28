using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class StaffAccountRepository : RepositoryBase<StaffAccount>, IStaffAccountRepository
{
    public StaffAccountRepository(AlmanalSqlContext context) : base(context)
    {
    }
}