using Almanal.Application.Common.Models.Fees.Models;
using Almanal.Application.Common.Persistence;

public interface IDuesAndFeesRequestRepository : IRepository<DuesAndFeesRequest>, IUnitOnlyRepository<DuesAndFeesRequest>
{
}