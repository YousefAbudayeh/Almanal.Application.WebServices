using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;

namespace Almanal.Application.Domain.Services.AuctionCompanies;

public interface IAuctionCompaniesService
{
    Task<Response<ICollection<AuctionCompanyViewModel>>> GetAuctionCompanies();
}