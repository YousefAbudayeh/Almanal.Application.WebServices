using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Users;

public class UserService : IUserService
{
    private readonly ICustomerAccountRepository customerRepository;
    private readonly IVehicleInCustodyRepository vehicleRepository;

    public UserService(ICustomerAccountRepository customerRepository, IVehicleInCustodyRepository vehicleRepository)
    {
        this.customerRepository = customerRepository;
        this.vehicleRepository = vehicleRepository;
    }

    public async Task<Response<UserProfileViewModel>> GetProfile(string subject)
    {
        var customerUid = Guid.Parse(subject);

        var customer = await customerRepository
            .GetQueryable()
            .Include(x => x.Establishment)
            .FirstOrDefaultAsync(x => x.CustomerAccountUid == customerUid);

        if (customer == null)
        {
            return Response.Fail<UserProfileViewModel>("User not found.");
        }

        var vm = ViewModelFactory.Create(customer);

        return Response<UserProfileViewModel>.Succeed(vm);
    }

    public async Task<Response<DashboardViewModel>> GetDashboard(string subject)
    {
        var customerUid = Guid.Parse(subject);

        var customer = await customerRepository
           .GetQueryable()
           .Include(x => x.Establishment)
           .FirstOrDefaultAsync(x => x.CustomerAccountUid == customerUid);

        if (customer == null)
        {
            return Response.Fail<DashboardViewModel>("User not found.");
        }

        var query = vehicleRepository
            .GetQueryable()
            .Where(x => x.CustomerAccountUid == customer.CustomerAccountUid);

        var response = new DashboardViewModel
        {
            TotalVehicles = await query.CountAsync(),

            ReturnedVehicles = await query.CountAsync(x => x.IsReturnedToLessee),

            AuctionedVehicles = await query.CountAsync(x => x.IsPurchasedByAuctionCo),

            VehiclesInWarehouse = await query.CountAsync(x => !x.IsReturnedToLessee && !x.IsPurchasedByAuctionCo)
        };

        return Response<DashboardViewModel>.Succeed(response);
    }
}