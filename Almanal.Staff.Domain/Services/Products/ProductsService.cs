using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models.Admin;
using Almanal.Application.Common.Persistence;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Almanal.Staff.Domain.Services.Products;

public class ProductsService : IProductsService
{
    private readonly IProductMasterRepository productRepository;
    private readonly IBrandMasterRepository brandRepository;
    private readonly IStaffAccountRepository staffRepository;

    public ProductsService(IProductMasterRepository productRepository, IBrandMasterRepository brandRepository, IStaffAccountRepository staffRepository)
    {
        this.productRepository = productRepository;
        this.brandRepository = brandRepository;
        this.staffRepository = staffRepository;
    }

    public async Task<Response<ICollection<ProductViewModel>>> GetProducts()
    {
        var products = await this.productRepository
            .GetQueryable()
            .Include(x => x.Brand)
            .OrderBy(x => x.MakerProductNameEn)
            .ToListAsync();

        var vm = products
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<ProductViewModel>>(vm);
    }

    public async Task<Response<ProductViewModel>> GetProduct(Guid makerProductCode)
    {
        var product = await this.productRepository
            .GetQueryable()
            .Include(x => x.Brand)
            .FirstOrDefaultAsync(x => x.MakerProductCode == makerProductCode);

        if (product is null)
        {
            return Response.Fail<ProductViewModel>("Product not found.");
        }

        return Response.Succeed(ViewModelFactory.Create(product));
    }

    public async Task<Response<Guid>> CreateProduct(StaffRequest staffRequest, ProductCreateRequest request)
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

        var brandExists = await this.brandRepository
            .GetQueryable()
            .AnyAsync(x => x.MakerBrandCode == request.MakerBrandCode);

        if (!brandExists)
        {
            return Response.Fail<Guid>("Brand not found.");
        }

        var exists = await this.productRepository
            .GetQueryable()
            .AnyAsync(x => x.MakerProductNameEn == request.MakerProductNameEn);

        if (exists)
        {
            return Response.Fail<Guid>("Product already exists.");
        }

        var product = DomainModelFactory.Create(request);

        await this.productRepository.Add(product);

        return Response.Succeed(product.MakerProductCode);
    }

    public async Task<Response> UpdateProduct(StaffRequest staffRequest, ProductUpdateRequest request)
    {
        var staff = await this.staffRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff == null)
        {
            return Response.Fail("Staff account not found.", HttpStatusCode.BadRequest);
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail("You are not authorized.", HttpStatusCode.Unauthorized);
        }

        var product = await this.productRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.MakerProductCode == request.MakerProductCode);

        if (product == null)
        {
            return Response.Fail("Product not found.", HttpStatusCode.BadRequest);
        }

        var brandExists = await this.brandRepository
            .GetQueryable()
            .AnyAsync(x => x.MakerBrandCode == request.MakerBrandCode);

        if (!brandExists)
        {
            return Response.Fail("Brand not found.", HttpStatusCode.BadRequest);
        }

        product.MakerBrandCode = request.MakerBrandCode;
        product.MakerProductNameEn = request.MakerProductNameEn;

        await this.productRepository.Update(product);

        return Response.Succeed();
    }
}