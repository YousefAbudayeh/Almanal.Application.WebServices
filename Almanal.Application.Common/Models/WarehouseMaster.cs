using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class WarehouseMaster
{
    [Key]
    public Guid WarehouseUid { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public ICollection<VehicleInCustody> Vehicles { get; set; } = [];
}