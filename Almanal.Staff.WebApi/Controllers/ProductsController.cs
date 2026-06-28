using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.Products;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.ViewModels;
using Almanal.Staff.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Staff.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductsService productsService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public ProductsController(IProductsService productsService, IStringLocalizer<SharedResource> localizer)
    {
        this.productsService = productsService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<ProductViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await this.productsService.GetProducts();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{makerProductCode:Guid}")]
    [ProducesResponseType(typeof(Response<ProductViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid makerProductCode)
    {
        var result = await this.productsService.GetProduct(makerProductCode);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] ProductCreateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.productsService.CreateProduct(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPut]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] ProductUpdateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.productsService.UpdateProduct(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}