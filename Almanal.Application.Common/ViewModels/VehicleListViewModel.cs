using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class VehicleListViewModel
{
    public Guid CaseId { get; set; }

    public string Brand { get; set; }

    public string Product { get; set; }

    public string Warehouse { get; set; }

    public string FinanceCompany { get; set; }

    public bool IsReturnedToLessee { get; set; }

    public bool IsPurchasedByAuctionCo { get; set; }
}