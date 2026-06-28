using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Identity;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Domain.Services.Users;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.Factories;
using Almanal.Staff.Shared.Responses.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;
using Tire.Zone.Hub.Common.Factories;
using DomainModelFactory = Almanal.Staff.Domain.Factories.DomainModelFactory;

namespace OnyxClinic.Admin.Domain.Services.V1.Users;

internal class StaffUsersService : IStaffUsersService
{
    private readonly IStaffAccountRepository usersRepository;
    private readonly ICustomerAccountPasswordRepository passwordRepository;
    private readonly IDefaultTokenProvider tokenProvider;

    public StaffUsersService(IStaffAccountRepository usersRepository, ICustomerAccountPasswordRepository passwordRepository, IDefaultTokenProvider tokenProvider)
    {
        this.usersRepository = usersRepository;
        this.passwordRepository = passwordRepository;
        this.tokenProvider = tokenProvider;
    }

    public async Task<Response> Create(StaffCreateRequest request)
    {
        if (request.ConfirmPassword != request.Password)
        {
            return Response.Fail("passwords do not match", HttpStatusCode.BadRequest);
        }

        var user = await usersRepository.GetQueryable().Where(u => u.Email == request.Email.ToLower()).FirstOrDefaultAsync();

        if (user is null)
        {
            user = DomainModelFactory.Create(request);
            await usersRepository.Add(user);

            var password = DomainModelFactory.CreatePassword(request.Password, user.StaffAccountUid);

            await this.passwordRepository.Add(password);
        }
        else
        {
            return Response.Fail("Registration failed. User email already exists.", HttpStatusCode.BadRequest);
        }

        return Response.Succeed("Registration successful");
    }

    public async Task<Response<UserLoginResponse>> Login(StaffLoginRequest request)
    {
        var staff = await usersRepository.GetQueryable().FirstOrDefaultAsync(c => c.Email == request.Email);

        if (staff is null)
        {
            return Response.Fail<UserLoginResponse>("Invalid email or password.");
        }

        var password = await passwordRepository.GetLatestActive(staff.StaffAccountUid);

        if (password is null)
        {
            return Response.Fail<UserLoginResponse>("No active password.");
        }

        var hash = PasswordHasher.Verify(password.Salt, password.Password, request.Password);

        if (!hash)
        {
            return Response.Fail<UserLoginResponse>("Invalid phone number or password.");
        }

        var now = DateTime.UtcNow;

        password.IsUsed = true;
        password.UsedAt = now;

        await this.passwordRepository.Update(password);

        var token = this.tokenProvider.GenerateToken(staff.Email, staff.StaffNameAr, new List<Claim> { ClaimFactory.Create(staff.StaffRoleType) });

        return ResponseFactory.CreateLoginResponse(staff, token);
    }
}