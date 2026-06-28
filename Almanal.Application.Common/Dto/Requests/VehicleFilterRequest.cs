using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.Dto.Requests;

public class VehicleFilterRequest
{
    public Guid? MakerProductCode { get; set; }

    public Guid? CurrentWarehouseUid { get; set; }

    public Guid? FinanceCoUid { get; set; }

    public Guid? AuctionCoUid { get; set; }

    public bool? IsReturnedToLessee { get; set; }

    public bool? IsPurchasedByAuctionCo { get; set; }
}
