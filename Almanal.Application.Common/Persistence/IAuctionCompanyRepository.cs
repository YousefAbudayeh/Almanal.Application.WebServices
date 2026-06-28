using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IAuctionCompanyRepository : IRepository<AuctionCompany>, IUnitOnlyRepository<AuctionCompany>
{
}