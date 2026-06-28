using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class AuctionCompanyRepository : RepositoryBase<AuctionCompany>, IAuctionCompanyRepository
{
    public AuctionCompanyRepository(AlmanalSqlContext context) : base(context)
    {
    }
}