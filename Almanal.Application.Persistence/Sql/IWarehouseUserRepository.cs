using Almanal.Application.Persistence.Sql;

internal sealed class WarehouseUserRepository : RepositoryBase<WarehouseUser>, IWarehouseUserRepository
{
    public WarehouseUserRepository(AlmanalSqlContext context) : base(context)
    {
    }
}