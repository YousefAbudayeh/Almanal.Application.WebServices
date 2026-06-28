using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class DeliveryTransferOrderDetail
{
    [Key]
    public Guid DeliveryOrderUid { get; set; }

    public Guid CaseId { get; set; }

    public DeliveryTransferOrderHeader Header { get; set; } = null!;

    public VehicleInCustody Vehicle { get; set; } = null!;
}