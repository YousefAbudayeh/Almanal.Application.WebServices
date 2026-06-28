using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.Accounts;

public class AccountService : IAccountService
{
    private readonly IStaffAccountRepository staffAccountRepository;
    public AccountService(IStaffAccountRepository staffAccountRepository)
    {
        this.staffAccountRepository = staffAccountRepository;
    }

    public async Task<Response<StaffProfileViewModel>> GetProfile(StaffRequest staffRequest)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff is null)
        {
            return Response.Fail<StaffProfileViewModel>("Staff account not found.");
        }

        var vm = ViewModelFactory.Create(staff);

        return Response.Succeed(vm);
    }
}