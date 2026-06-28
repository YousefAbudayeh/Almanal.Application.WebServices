using Almanal.Application.Common.Persistence;
using Medallion.Threading;

namespace Almanal.Application.Persistence.Sql;
public class SqlDistributedLockProvider : ISynchLockProvider
{
    private readonly IDistributedLockProvider synchronizationProvider;

    public SqlDistributedLockProvider(IDistributedLockProvider synchronizationProvider)
    {
        this.synchronizationProvider = synchronizationProvider;
    }

    public ISynchLock Acquire(string key)
    {
        var distributedLock = this.synchronizationProvider.CreateLock(key);
        var handle = distributedLock.Acquire(TimeSpan.FromSeconds(30));

        return new SqlSynchLock(handle);
    }

    public async Task<ISynchLock> AcquireAsync(string key)
    {
        var distributedLock = this.synchronizationProvider.CreateLock(key);
        var handle = await distributedLock.AcquireAsync(TimeSpan.FromSeconds(30));

        return new SqlSynchLock(handle);
    }
}