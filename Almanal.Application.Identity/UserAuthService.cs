namespace Almanal.Application.Identity;

using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models;
using Common.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Net;
using Tire.Zone.Hub.Common.Factories;

public class UserAuthService : IUserAuthService
{
    private readonly ICustomerAccountEstablishmentRepository establishmentRepository;
    private readonly ICustomerAccountRepository customerAccountRepository;
    private readonly ICustomerAccountPasswordRepository passwordRepository;
    private readonly IDefaultTokenProvider tokenProvider;
    public UserAuthService(ICustomerAccountEstablishmentRepository establishmentRepository, 
        ICustomerAccountRepository customerAccountRepository, 
        ICustomerAccountPasswordRepository passwordRepository, 
        IDefaultTokenProvider tokenProvider)
    {
        this.tokenProvider = tokenProvider;
        this.establishmentRepository = establishmentRepository;
        this.passwordRepository = passwordRepository;
        this.customerAccountRepository = customerAccountRepository;
    }
    public async Task<Response<LoginResponse>> Login(LoginRequest request)
    {
        var customer = await customerAccountRepository.GetQueryable().FirstOrDefaultAsync(c => c.PhoneNumber == request.Phone);

        if (customer is null)
        {
            return Response.Fail<LoginResponse>("Invalid phone number or password.");
        }

        var password = await passwordRepository.GetLatestActive(customer.CustomerAccountUid);

        if (password is null)
        {
            return Response.Fail<LoginResponse>("No active password.");
        }

        var hash = PasswordHasher.Verify(password.Salt, password.Password, request.Password);

        if (!hash)
        {
            return Response.Fail<LoginResponse>("Invalid phone number or password.");
        }

        var now = DateTime.UtcNow;

        password.IsUsed = true;
        password.UsedAt = now;

        await this.passwordRepository.Update(password);

        var token = this.tokenProvider.GenerateToken(customer.CustomerAccountUid.ToString(), customer.Establishment.EstablishmentNameEn);

        return ResponseFactory.CreateLoginResponse(customer, token);
    }

    public async Task<Response<RegistrationResponse>> Register(RegistrationRequest request)
    {
        if (request.Password != request.ConfirmPassword)
        {
            return Response<RegistrationResponse>.Fail("Passwords do not match.", HttpStatusCode.BadRequest);
        }

        var existing = await this.customerAccountRepository
            .GetQueryable()
            .AnyAsync(x => x.PhoneNumber == request.Phone);

        if (existing)
        {
            return Response<RegistrationResponse>.Fail("Phone number already registered.", HttpStatusCode.BadRequest);
        }

        var establishment = await this.establishmentRepository
            .GetQueryable()
            .FirstOrDefaultAsync();

        if (establishment == null)
        {
            return Response<RegistrationResponse>.Fail("No establishment found.", HttpStatusCode.NotFound);
        }

        var customer = IdentityModelFactory.CreateUser(request);

        await this.establishmentRepository.Add(customer);

        var password = IdentityModelFactory.CreatePassword(customer.CustomerEstUid, request.Password);

        await this.passwordRepository.Add(password);

        return ResponseFactory.CreateRegisterResponse(customer);
    }
}