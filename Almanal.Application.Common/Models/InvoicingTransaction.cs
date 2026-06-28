using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class InvoicingTransaction
{
    [Key]
    public Guid InvoiceId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public Guid ExitId { get; set; }

    public Guid FinanceCoUid { get; set; }

    public Guid AuctionCoUid { get; set; }
}