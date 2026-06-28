using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class CustomerAccountRepository : RepositoryBase<CustomerAccount>, ICustomerAccountRepository
{
    public CustomerAccountRepository(AlmanalSqlContext context) : base(context)
    {
    }
}