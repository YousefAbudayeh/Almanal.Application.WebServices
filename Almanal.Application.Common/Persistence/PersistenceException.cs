namespace Almanal.Application.Common.Persistence;

public class PersistenceException : Exception
{
    public PersistenceException(string message, string code)
        : base(message)
    {
        this.Code = code;   
    }

    public string Code { get; }
}