namespace Almanal.Application.Persistence.Sql;

using Almanal.Application.Common.Persistence;
using Medallion.Threading;

public class SqlSynchLock : ISynchLock
{
    private readonly IDistributedSynchronizationHandle synchronizationHandle;

    public SqlSynchLock(IDistributedSynchronizationHandle synchronizationHandle)
    {
        this.synchronizationHandle = synchronizationHandle;
    }

    public void Dispose()
    {
        this.synchronizationHandle.Dispose();
    }
}