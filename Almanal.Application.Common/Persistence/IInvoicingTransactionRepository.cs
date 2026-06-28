using Almanal.Application.Common.Models;
using Almanal.Application.Common.Persistence;

public interface IInvoicingTransactionRepository : IRepository<InvoicingTransaction>, IUnitOnlyRepository<InvoicingTransaction>
{
}