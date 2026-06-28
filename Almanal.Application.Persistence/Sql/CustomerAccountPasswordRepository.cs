using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;
using Microsoft.EntityFrameworkCore;
using Polly;

internal sealed class CustomerAccountPasswordRepository : RepositoryBase<CustomerAccountPassword>, ICustomerAccountPasswordRepository
{
    public CustomerAccountPasswordRepository(AlmanalSqlContext context) : base(context)
    {

    }

    public async Task<CustomerAccountPassword?> GetLatestActive(Guid customerAccountUid)
    {
        return await this.context.CustomerAccountPasswords
            .Where(x =>
                x.CustomerAccountUid == customerAccountUid &&
                !x.IsUsed &&
                x.ExpiryDate > DateTime.UtcNow)
            .OrderByDescending(x => x.ExpiryDate)
            .FirstOrDefaultAsync();
    }
}