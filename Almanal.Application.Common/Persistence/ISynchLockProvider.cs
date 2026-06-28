namespace Almanal.Application.Common.Persistence;

public interface ISynchLockProvider
{
    ISynchLock Acquire(string key);

    Task<ISynchLock> AcquireAsync(string key); 
}