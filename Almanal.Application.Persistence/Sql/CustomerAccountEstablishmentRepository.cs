using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class CustomerAccountEstablishmentRepository: RepositoryBase<CustomerAccountEstablishment>, ICustomerAccountEstablishmentRepository
{
    public CustomerAccountEstablishmentRepository(AlmanalSqlContext context) : base(context)
    {
    }
}