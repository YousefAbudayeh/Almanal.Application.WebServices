using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IStaffAccountRepository : IRepository<StaffAccount>, IUnitOnlyRepository<StaffAccount>
{

}