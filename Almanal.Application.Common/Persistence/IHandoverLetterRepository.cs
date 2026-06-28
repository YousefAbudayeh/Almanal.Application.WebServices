using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IHandoverLetterRepository : IRepository<HandoverLetter>, IUnitOnlyRepository<HandoverLetter>
{
}