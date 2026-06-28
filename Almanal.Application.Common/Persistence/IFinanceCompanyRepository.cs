using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IFinanceCompanyRepository : IRepository<FinanceCompany>, IUnitOnlyRepository<FinanceCompany>
{
}