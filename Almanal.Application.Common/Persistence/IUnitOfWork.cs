using static System.Net.WebRequestMethods;

namespace Almanal.Application.Common.Persistence;

/// <summary>
/// Only use it if you need manual Transaction behaviour.
/// </summary>
public interface IUnitOfWork
{
    IDisposable StartTransaction();

    Task SaveAsync();

    int Save();

    void Commit();

    Task CommitAsync();
}