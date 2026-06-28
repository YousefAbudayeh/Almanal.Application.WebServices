using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Application.Domain.Services.AuctionCompanies;
using Almanal.Staff.Domain.Services.FinanceCompanies;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.ViewModels;
using Almanal.Staff.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using IAuctionCompaniesService = Almanal.Staff.Domain.Services.FinanceCompanies.IAuctionCompaniesService;

namespace Almanal.Staff.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuctionController : ControllerBase
{
    private readonly IAuctionCompaniesService auctionCompaniesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public AuctionController(IAuctionCompaniesService auctionCompaniesService, IStringLocalizer<SharedResource> localizer)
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

    [HttpGet("{auctionCoUid:guid}")]
    [ProducesResponseType(typeof(Response<AuctionCompanyViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid auctionCoUid)
    {
        var result = await this.auctionCompaniesService.GetAuctionCompany(auctionCoUid);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(AuctionCompanyCreateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.auctionCompaniesService.CreateAuctionCompany(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPut]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(AuctionCompanyUpdateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.auctionCompaniesService.UpdateAuctionCompany(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}