using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface ICustomerAccountPasswordRepository : IRepository<CustomerAccountPassword>, IUnitOnlyRepository<CustomerAccountPassword>
{
    Task<CustomerAccountPassword?> GetLatestActive(Guid customerAccountUid);
}