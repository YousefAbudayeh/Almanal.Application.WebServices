using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Almanal.Staff.Domain.Services.FinanceCompanies;

public class FinanceCompaniesService : IFinanceCompaniesService
{
    private readonly IFinanceCompanyRepository financeCompanyRepository;
    private readonly IStaffAccountRepository staffAccountRepository;

    public FinanceCompaniesService(IFinanceCompanyRepository financeCompanyRepository, IStaffAccountRepository staffAccountRepository)
    {
        this.financeCompanyRepository = financeCompanyRepository;
        this.staffAccountRepository = staffAccountRepository;
    }

    public async Task<Response<ICollection<FinanceCompanyViewModel>>> GetFinanceCompanies()
    {
        var companies = await this.financeCompanyRepository
            .GetQueryable()
            .OrderBy(x => x.FinanceCoName)
            .ToListAsync();

        var vm = companies.Select(c => ViewModelFactory.Create(c)).ToList();

        return Response.Succeed<ICollection<FinanceCompanyViewModel>>(vm);
    }

    public async Task<Response<FinanceCompanyViewModel>> GetFinanceCompany(Guid financeCoUid)
    {
        var company = await this.financeCompanyRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.FinanceCoUid == financeCoUid);

        if (company is null)
        {
            return Response.Fail<FinanceCompanyViewModel>("Finance company not found.");
        }

        var vm = ViewModelFactory.Create(company);

        return Response.Succeed(vm);
    }

    public async Task<Response<Guid>> CreateFinanceCompany(StaffRequest staffRequest, FinanceCompanyCreateRequest request)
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

        var exists = await this.financeCompanyRepository
            .GetQueryable()
            .AnyAsync(c => c.FinanceCoName == request.FinanceCompanyName);

        if (exists)
        {
            return Response.Fail<Guid>("Finance company already exists.");
        }

        var financeCompany = DomainModelFactory.Create(request);

        await this.financeCompanyRepository.Add(financeCompany);

        return Response.Succeed(financeCompany.FinanceCoUid);
    }

    public async Task<Response> UpdateFinanceCompany(StaffRequest staffRequest, FinanceCompanyUpdateRequest request)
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

        var company = await this.financeCompanyRepository
            .GetQueryable()
            .FirstOrDefaultAsync(c => c.FinanceCoUid == request.FinanceCoUid);

        if (company == null)
        {
            return Response.Fail("Finance company not found.", HttpStatusCode.BadRequest);
        }

        company.FinanceCoName = request.FinanceCompanyName;

        await this.financeCompanyRepository.Update(company);

        return Response.Succeed();
    }

}