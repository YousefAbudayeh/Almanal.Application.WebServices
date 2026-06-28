using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface ICustomerAccountRepository : IRepository<CustomerAccount>, IUnitOnlyRepository<CustomerAccount>
{
}