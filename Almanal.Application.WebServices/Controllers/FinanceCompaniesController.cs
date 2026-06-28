using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.ViewModels;
using Almanal.Application.Domain.Services.FinanceCompanies;
using Almanal.Application.WebServices.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers;

[Authorize]
[Route("api/finance-companies")]
[ApiController]
public class FinanceCompaniesController : ControllerBase
{
    private readonly IFinanceCompaniesService financeCompaniesService;
    private readonly IStringLocalizer<SharedResource> localizer;

    public FinanceCompaniesController(IFinanceCompaniesService financeCompaniesService, IStringLocalizer<SharedResource> localizer)
    {
        this.financeCompaniesService = financeCompaniesService;
        this.localizer = localizer;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Response<ICollection<FinanceCompanyViewModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFinanceCompanies()
    {
        var result = await this.financeCompaniesService.GetFinanceCompanies();

        return this.HttpContext.ToJsonResult(result, this.localizer);
    }
}