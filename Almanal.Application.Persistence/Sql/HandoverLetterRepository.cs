using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class HandoverLetterRepository : RepositoryBase<HandoverLetter>, IHandoverLetterRepository
{
    public HandoverLetterRepository(AlmanalSqlContext context) : base(context)
    {
    }
}