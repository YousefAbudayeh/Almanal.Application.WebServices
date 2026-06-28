using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class DeliveryTransferOrderHeader
{
    [Key]
    public Guid DeliveryOrderUid { get; set; }

    public string OrderRefNumber { get; set; } = string.Empty;

    public Guid FromWarehouseUid { get; set; }

    public Guid DestinationWarehouseUid { get; set; }

    public Guid FinanceCoUid { get; set; }

    public Guid AuctionCoUid { get; set; }

    public ICollection<DeliveryTransferOrderDetail> Details { get; set; } = [];
}