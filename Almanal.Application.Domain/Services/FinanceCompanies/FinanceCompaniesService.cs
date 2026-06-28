using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Almanal.Application.Domain.Services.FinanceCompanies;

public class FinanceCompaniesService : IFinanceCompaniesService
{
    private readonly IFinanceCompanyRepository financeCompanyRepository;

    public FinanceCompaniesService(IFinanceCompanyRepository financeCompanyRepository)
    {
        this.financeCompanyRepository = financeCompanyRepository;
    }

    public async Task<Response<ICollection<FinanceCompanyViewModel>>> GetFinanceCompanies()
    {
        var companies = await this.financeCompanyRepository
            .GetQueryable()
            .OrderBy(x => x.FinanceCoName)
            .ToListAsync();

        var vm = companies
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<FinanceCompanyViewModel>>(vm);
    }
}