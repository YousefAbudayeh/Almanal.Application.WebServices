using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class VehicleDetailsViewModel
{
    public Guid CaseId { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Product { get; set; } = string.Empty;

    public string Warehouse { get; set; } = string.Empty;

    public string FinanceCompany { get; set; } = string.Empty;

    public string AuctionCompany { get; set; } = string.Empty;

    public bool IsReturnedToLessee { get; set; }

    public bool IsPurchasedByAuctionCo { get; set; }

    public DateTime? WarehouseEntryDate { get; set; }

    public DateTime? WarehouseExitDate { get; set; }
}