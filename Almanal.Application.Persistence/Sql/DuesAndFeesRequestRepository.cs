using Almanal.Application.Common.Models.Fees.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class DuesAndFeesRequestRepository: RepositoryBase<DuesAndFeesRequest>, IDuesAndFeesRequestRepository
{
    public DuesAndFeesRequestRepository(AlmanalSqlContext context) : base(context)
    {
    }
}