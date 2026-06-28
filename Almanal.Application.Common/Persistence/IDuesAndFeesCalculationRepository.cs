using Almanal.Application.Common.Models.Fees.Models;
using Almanal.Application.Common.Persistence;

public interface IDuesAndFeesCalculationRepository : IRepository<DuesAndFeesCalculation>, IUnitOnlyRepository<DuesAndFeesCalculation>
{
}