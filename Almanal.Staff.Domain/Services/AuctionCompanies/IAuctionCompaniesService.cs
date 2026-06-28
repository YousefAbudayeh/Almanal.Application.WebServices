using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;

namespace Almanal.Staff.Domain.Services.FinanceCompanies;

public interface IAuctionCompaniesService
{
    Task<Response<ICollection<AuctionCompanyViewModel>>> GetAuctionCompanies();

    Task<Response<AuctionCompanyViewModel>> GetAuctionCompany(Guid auctionCoUid);

    Task<Response<Guid>> CreateAuctionCompany(StaffRequest staffRequest, AuctionCompanyCreateRequest request);

    Task<Response> UpdateAuctionCompany(StaffRequest staffRequest, AuctionCompanyUpdateRequest request);
}