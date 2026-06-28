using Almanal.Application.Common.Models.Fees.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class DuesAndFeesCalculationRepository : RepositoryBase<DuesAndFeesCalculation>, IDuesAndFeesCalculationRepository
{
    public DuesAndFeesCalculationRepository(AlmanalSqlContext context) : base(context)
    {
    }
}