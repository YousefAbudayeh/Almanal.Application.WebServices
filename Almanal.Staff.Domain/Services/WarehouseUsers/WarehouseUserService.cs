using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Identity;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.Factories;
using Almanal.Staff.Shared.Responses.Staffs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Almanal.Staff.Domain.Services.WarehouseUsers;

public class WarehouseUserService : IWarehouseUserService
{
    private readonly IStaffAccountRepository staffAccountRepository;
    private readonly IWarehouseUserRepository warehouseUserRepository;
    private readonly IWarehouseMasterRepository warehouseMasterRepository;
    private readonly ICustomerAccountPasswordRepository passwordRepository;
    private readonly IDefaultTokenProvider tokenProvider;

    public WarehouseUserService(IStaffAccountRepository staffAccountRepository, 
        IWarehouseUserRepository warehouseUserRepository, 
        IWarehouseMasterRepository warehouseMasterRepository, 
        ICustomerAccountPasswordRepository passwordRepository, IDefaultTokenProvider tokenProvider)
    {
        this.staffAccountRepository = staffAccountRepository;
        this.warehouseUserRepository = warehouseUserRepository;
        this.warehouseMasterRepository = warehouseMasterRepository;
        this.passwordRepository = passwordRepository;
        this.tokenProvider = tokenProvider;
    }

    public async Task<Response<Guid>> CreateWarehouseUser(StaffRequest staffRequest, WarehouseUserCreateRequest request)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff is null)
        {
            return Response.Fail<Guid>("Staff account not found.");
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail<Guid>("You are not authorized to create warehouse users.");
        }

        var warehouseExists = await this.warehouseMasterRepository
            .GetQueryable()
            .AnyAsync(x => x.WarehouseUid == request.WarehouseUid);

        if (!warehouseExists)
        {
            return Response.Fail<Guid>("Warehouse not found.");
        }

        var emailExists = await this.warehouseUserRepository
            .GetQueryable()
            .AnyAsync(x => x.Email == request.EmailAddress);

        if (emailExists)
        {
            return Response.Fail<Guid>("Email address already exists.");
        }

        var warehouseUser = Factories.DomainModelFactory.Create(request);

        await this.warehouseUserRepository.Add(warehouseUser);

        var password = Factories.DomainModelFactory.CreatePassword(request.Password, null, warehouseUser.WarehouseUserId);

        await this.passwordRepository.Add(password);

        return Response.Succeed(warehouseUser.WarehouseUserId);
    }

    public async Task<Response<UserLoginResponse>> Login(WarehouseUserLoginRequest request)
    {
        var warehouseUser = await this.warehouseUserRepository
            .GetQueryable()
            .Include(x => x.CustomerPasswords)
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (warehouseUser == null)
        {
            return Response.Fail<UserLoginResponse>("Invalid email or password.");
        }

        var password = await this.passwordRepository.GetLatestActive(warehouseUser.WarehouseUserId);

        if (password == null)
        {
            return Response.Fail<UserLoginResponse>("No active password.");
        }

        var valid = PasswordHasher.Verify(password.Salt, password.Password, request.Password);

        if (!valid)
        {
            return Response.Fail<UserLoginResponse>("Invalid email or password.");
        }

        password.IsUsed = true;
        password.UsedAt = DateTime.UtcNow;

        await this.passwordRepository.Update(password);

        var token = this.tokenProvider.GenerateToken(warehouseUser.Email, warehouseUser.StaffNameAr, new List<Claim> { ClaimFactory.Create(warehouseUser.StaffRoleType) });

        return Shared.Factories.ResponseFactory.CreateLoginResponse(warehouseUser, token);
    }
}