using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.Accounts;

public interface IAccountService
{
    Task<Response<StaffProfileViewModel>> GetProfile(StaffRequest staffRequest);
}