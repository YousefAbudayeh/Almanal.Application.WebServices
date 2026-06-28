using Almanal.Application.Common.Persistence;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Almanal.Application.Persistence.Sql;
/// <summary>
/// Only use this UnitOfWork if you need manual Transaction behaviour.
/// This is the best approach since common context is required considering each repository implements SaveChanges.
/// https://docs.microsoft.com/en-us/ef/core/saving/transactions
/// NOTE: Manually controlling transactions in this way is incompatible with implicitly invoked retrying execution strategies.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AlmanalSqlContext context;


    private IDbContextTransaction dbContextTransaction;

    public UnitOfWork(AlmanalSqlContext context)
    {
        this.context = context;
    }

    public async Task SaveAsync()
    {
        try
        {
            await this.context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            if (e.InnerException is PostgresException pe)
            {
                throw new PersistenceException(pe.Message, pe.SqlState);
            }

            throw;
        }
    }

    public int Save()
    {
        return this.context.SaveChanges();
    }

    public IDisposable StartTransaction()
    {
        this.dbContextTransaction = this.context.Database.BeginTransaction();
        return this.dbContextTransaction;
    }

    public void Commit()
    {
        // Commit transaction if all commands succeed, transaction will auto-rollback when disposed if either commands fails
        this.dbContextTransaction.Commit();

        //try
        //{
        //}
        //catch (Exception ex)
        //{
        //    throw;
        //}
    }

    public async Task CommitAsync()
    {
        await this.dbContextTransaction.CommitAsync();
    }
}