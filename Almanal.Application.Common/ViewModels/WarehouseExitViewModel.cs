using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class WarehouseExitViewModel
{
    public Guid ExitId { get; set; }

    public Guid CaseId { get; set; }

    public Guid WarehouseUid { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public Guid DeliveryOrderUid { get; set; }

    public string ReceiverName { get; set; } = string.Empty;

    public string ReceiverId { get; set; } = string.Empty;
}