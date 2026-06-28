using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.Products;
using Almanal.Application.WebServices.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/products")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductsService productsService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public ProductsController(
        IProductsService productsService,
        IStringLocalizer<SharedResource> localizer)
    {
        this.productsService = productsService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<ProductViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts()
    {
        var result = await this.productsService.GetProducts();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{makerBrandCode:int}")]
    [ProducesResponseType(typeof(Response<ICollection<ProductViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsByBrand(Guid makerBrandCode)
    {
        var result = await this.productsService.GetProducts(makerBrandCode);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}