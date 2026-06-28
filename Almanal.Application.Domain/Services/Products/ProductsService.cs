using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Almanal.Application.Domain.Services.Products;

public class ProductsService : IProductsService
{
    private readonly IProductMasterRepository productRepository;

    public ProductsService(IProductMasterRepository productRepository)
    {
        this.productRepository = productRepository;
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

    public async Task<Response<ICollection<ProductViewModel>>> GetProducts(Guid makerBrandCode)
    {
        var products = await this.productRepository
            .GetQueryable()
            .Include(x => x.Brand)
            .Where(x => x.MakerBrandCode == makerBrandCode)
            .OrderBy(x => x.MakerProductNameEn)
            .ToListAsync();

        var vm = products
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<ProductViewModel>>(vm);
    }
}