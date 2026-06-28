using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class WarehouseEntryViewModel
{
    public Guid EntryId { get; set; }

    public Guid CaseId { get; set; }

    public Guid WarehouseUid { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public Guid DeliveryOrderUid { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public string DriverId { get; set; } = string.Empty;
}