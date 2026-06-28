namespace Almanal.Application.Common.Persistence;

public interface IUnitOnlyRepository<T>
{
    /// <summary>
    /// Doesn't call context save.
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    void AddOnly(T model);

    void AddOnlyRange(ICollection<T> models);

    void UpdateOnlyRange(ICollection<T> models);

    void UpdateOnly(T model);

    void DeleteOnly(T model);

    void DeleteOnlyRange(ICollection<T> models);
}