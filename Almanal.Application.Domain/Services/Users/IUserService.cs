using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Users;

public interface IUserService
{
    Task<Response<UserProfileViewModel>> GetProfile(string subject);

    Task<Response<DashboardViewModel>> GetDashboard(string subject);
}