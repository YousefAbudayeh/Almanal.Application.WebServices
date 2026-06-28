using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Almanal.Staff.Domain.Services.FinanceCompanies;

public class AuctionCompaniesService : IAuctionCompaniesService
{
    private readonly IAuctionCompanyRepository auctionCompanyRepository;
    private readonly IStaffAccountRepository staffAccountRepository;

    public AuctionCompaniesService(IAuctionCompanyRepository auctionCompanyRepository, IStaffAccountRepository staffAccountRepository)
    {
        this.auctionCompanyRepository = auctionCompanyRepository;
        this.staffAccountRepository = staffAccountRepository;
    }

    public async Task<Response<Guid>> CreateAuctionCompany(StaffRequest staffRequest, AuctionCompanyCreateRequest request)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.Email == staffRequest.Email);

        if (staff == null)
        {
            return Response.Fail<Guid>("Staff account not found.");
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail<Guid>("You are not authorized.");
        }

        var exists = await this.auctionCompanyRepository
            .GetQueryable()
            .AnyAsync(c => c.AuctionCoName == request.AuctionCompanyName);

        if (exists)
        {
            return Response.Fail<Guid>("Auction company already exists.");
        }

        var company = DomainModelFactory.Create(request);

        await this.auctionCompanyRepository.Add(company);

        return Response.Succeed(company.AuctionCoUid);
    }

    public async Task<Response<ICollection<AuctionCompanyViewModel>>> GetAuctionCompanies()
    {
        var companies = await this.auctionCompanyRepository
            .GetQueryable()
            .OrderBy(c => c.AuctionCoName)
            .ToListAsync();

        var vm = companies.Select(c => ViewModelFactory.Create(c)).ToList();

        return Response.Succeed<ICollection<AuctionCompanyViewModel>>(vm);
    }

    public async Task<Response<AuctionCompanyViewModel>> GetAuctionCompany(Guid auctionCoUid)
    {
        var company = await this.auctionCompanyRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.AuctionCoUid == auctionCoUid);

        if (company == null)
        {
            return Response.Fail<AuctionCompanyViewModel>("Auction company not found.");
        }

        return Response.Succeed(ViewModelFactory.Create(company));
    }

    public async Task<Response> UpdateAuctionCompany(StaffRequest staffRequest, AuctionCompanyUpdateRequest request)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.Email == staffRequest.Email);

        if (staff == null)
        {
            return Response.Fail("Staff account not found.", HttpStatusCode.BadRequest);
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail("You are not authorized.", HttpStatusCode.Unauthorized);
        }

        var company = await this.auctionCompanyRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.AuctionCoUid == request.AuctionCoUid);

        if (company == null)
        {
            return Response.Fail("Auction company not found.", HttpStatusCode.BadRequest);
        }

        company.AuctionCoName = request.AuctionCompanyName;

        await this.auctionCompanyRepository.Update(company);

        return Response.Succeed();
    }
}