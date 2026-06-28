using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.Brands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandsService brandsService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public BrandsController(IBrandsService brandsService, IStringLocalizer<SharedResource> localizer)
    {
        this.brandsService = brandsService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<BrandViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await this.brandsService.GetBrands();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}