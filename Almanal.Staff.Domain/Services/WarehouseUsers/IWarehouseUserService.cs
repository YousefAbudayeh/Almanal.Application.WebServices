using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.Responses.Staffs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.WarehouseUsers;

public interface IWarehouseUserService
{
    Task<Response<Guid>> CreateWarehouseUser(StaffRequest staffRequest, WarehouseUserCreateRequest request);
    Task<Response<UserLoginResponse>> Login(WarehouseUserLoginRequest request);
}