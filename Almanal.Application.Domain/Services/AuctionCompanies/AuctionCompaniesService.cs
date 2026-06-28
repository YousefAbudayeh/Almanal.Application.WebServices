using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.Models.Admin;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Almanal.Application.Domain.Services.AuctionCompanies;

public class AuctionCompaniesService : IAuctionCompaniesService
{
    private readonly IAuctionCompanyRepository auctionCompanyRepository;

    public AuctionCompaniesService(IAuctionCompanyRepository auctionCompanyRepository)
    {
        this.auctionCompanyRepository = auctionCompanyRepository;
    }

    public async Task<Response<ICollection<AuctionCompanyViewModel>>> GetAuctionCompanies()
    {
        var companies = await this.auctionCompanyRepository
            .GetQueryable()
            .OrderBy(x => x.AuctionCoName)
            .ToListAsync();

        var vm = companies
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<AuctionCompanyViewModel>>(vm);
    }
}