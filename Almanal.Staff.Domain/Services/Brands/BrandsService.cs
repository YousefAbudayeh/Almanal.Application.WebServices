using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models.Admin;
using Almanal.Application.Common.Persistence;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Almanal.Staff.Domain.Services.Brands;

public class BrandsService : IBrandsService
{
    private readonly IBrandMasterRepository brandRepository;
    private readonly IStaffAccountRepository staffRepository;

    public BrandsService(IBrandMasterRepository brandRepository, IStaffAccountRepository staffRepository)
    {
        this.brandRepository = brandRepository;
        this.staffRepository = staffRepository;
    }

    public async Task<Response<ICollection<BrandViewModel>>> GetBrands()
    {
        var brands = await this.brandRepository
            .GetQueryable()
            .OrderBy(x => x.MakerBrandNameEn)
            .ToListAsync();

        var vm = brands
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<BrandViewModel>>(vm);
    }

    public async Task<Response<BrandViewModel>> GetBrand(Guid makerBrandCode)
    {
        var brand = await this.brandRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.MakerBrandCode == makerBrandCode);

        if (brand is null)
        {
            return Response.Fail<BrandViewModel>("Brand not found.");
        }

        var vm = ViewModelFactory.Create(brand);

        return Response.Succeed(vm);
    }

    public async Task<Response<Guid>> CreateBrand(StaffRequest staffRequest, BrandCreateRequest request)
    {
        var staff = await this.staffRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff is null)
        {
            return Response.Fail<Guid>("Staff account not found.");
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail<Guid>("You are not authorized.");
        }

        var exists = await this.brandRepository
            .GetQueryable()
            .AnyAsync(x => x.MakerBrandNameEn == request.MakerBrandNameEn);

        if (exists)
        {
            return Response.Fail<Guid>("Brand already exists.");
        }

        var brand = DomainModelFactory.Create(request);

        await this.brandRepository.Add(brand);

        return Response.Succeed(brand.MakerBrandCode);
    }

    public async Task<Response> UpdateBrand(StaffRequest staffRequest, BrandUpdateRequest request)
    {
        var staff = await this.staffRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff is null)
        {
            return Response.Fail("Staff account not found.", HttpStatusCode.BadRequest);
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail("You are not authorized.", HttpStatusCode.Unauthorized);
        }

        var brand = await this.brandRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.MakerBrandCode == request.MakerBrandCode);

        if (brand == null)
        {
            return Response.Fail("Brand not found.", HttpStatusCode.BadRequest);
        }

        brand.MakerBrandNameEn = request.MakerBrandNameEn;

        await this.brandRepository.Update(brand);

        return Response.Succeed();
    }
}