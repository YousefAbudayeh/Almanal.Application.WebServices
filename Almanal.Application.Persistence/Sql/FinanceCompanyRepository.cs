using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class FinanceCompanyRepository  : RepositoryBase<FinanceCompany>, IFinanceCompanyRepository
{
    public FinanceCompanyRepository(AlmanalSqlContext context) : base(context)
    {
    }
}