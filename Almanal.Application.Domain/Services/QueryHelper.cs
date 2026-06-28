using Almanal.Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services;

public class QueryHelper
{
    private readonly ICustomerAccountRepository customerRepository;
    public QueryHelper(ICustomerAccountRepository customerRepository)
    {
        this.customerRepository = customerRepository;
    }
    public async Task<CustomerAccount?> GetCustomer(string subject)
    {
        var customerUid = Guid.Parse(subject);

        return await this.customerRepository
            .GetQueryable()
            .Include(x => x.Establishment)
            .FirstOrDefaultAsync(x => x.CustomerAccountUid == customerUid);
    }
}