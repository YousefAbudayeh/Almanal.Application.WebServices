using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class WarehouseEntry
{
    [Key]
    public Guid EntryId { get; set; }

    public Guid CaseId { get; set; }

    public Guid WarehouseUid { get; set; }

    public string DriverId { get; set; } = string.Empty;

    public string DriverName { get; set; } = string.Empty;

    public Guid DeliveryOrderUid { get; set; }

    public DateTime EnteredAt { get; set; }

    public VehicleInCustody Vehicle { get; set; } = null!;

    public WarehouseMaster Warehouse { get; set; } = null!;
}