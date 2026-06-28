using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.Dto.Requests;

public class AddVehicleRequest
{
    public Guid ProductId { get; set; }
    public Guid? FinanceCompanyId { get; set; }
    public Guid? AuctionCompanyId { get; set; }
    public Guid CurrentWarehouseId { get; set; }
    public string ChassisNumber { get; set; }
    public string? Notes { get; set; }
}