using Almanal.Application.Common.Models;
using Almanal.Application.Persistence.Sql;

internal sealed class InvoicingTransactionRepository : RepositoryBase<InvoicingTransaction>, IInvoicingTransactionRepository
{
    public InvoicingTransactionRepository(AlmanalSqlContext context) : base(context)
    {
    }
}