using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Services.FinanceCompanies;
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
public class FinanceCompaniesController : ControllerBase
{
    private readonly IFinanceCompaniesService financeCompaniesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public FinanceCompaniesController(
        IFinanceCompaniesService financeCompaniesService,
        IStringLocalizer<SharedResource> localizer)
    {
        this.financeCompaniesService = financeCompaniesService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<FinanceCompanyViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await this.financeCompaniesService.GetFinanceCompanies();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [HttpGet("{financeCoUid:guid}")]
    [ProducesResponseType(typeof(Response<FinanceCompanyViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid financeCoUid)
    {
        var result = await this.financeCompaniesService.GetFinanceCompany(financeCoUid);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(Response<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(FinanceCompanyCreateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.financeCompaniesService.CreateFinanceCompany(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }

    [Authorize(Roles = nameof(StaffRoleType.Admin))]
    [HttpPut]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(FinanceCompanyUpdateRequest request)
    {
        var staffRequest = this.HttpContext.ExtractUser();

        var result = await this.financeCompaniesService.UpdateFinanceCompany(staffRequest, request);

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}