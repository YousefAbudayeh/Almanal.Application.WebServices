using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.AuctionCompanies;
using Almanal.Application.Domain.Services.Brands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AuctionCompaniesController : ControllerBase
{
    private readonly IAuctionCompaniesService auctionCompaniesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public AuctionCompaniesController(IAuctionCompaniesService auctionCompaniesService, IStringLocalizer<SharedResource> localizer)
    {
        this.auctionCompaniesService = auctionCompaniesService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<AuctionCompanyViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await this.auctionCompaniesService.GetAuctionCompanies();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}