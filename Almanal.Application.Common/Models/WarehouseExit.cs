using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class WarehouseExit
{
    [Key]
    public Guid ExitId { get; set; }

    public Guid CaseId { get; set; }

    public Guid WarehouseUid { get; set; }

    public string ReceiverId { get; set; } = string.Empty;

    public string ReceiverName { get; set; } = string.Empty;

    public Guid DeliveryOrderUid { get; set; }

    public DateTime ExitedAt { get; set; }

    public VehicleInCustody Vehicle { get; set; } = null!;

    public WarehouseMaster Warehouse { get; set; } = null!;
}