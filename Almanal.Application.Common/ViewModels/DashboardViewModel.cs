using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class DashboardViewModel
{
    public int TotalVehicles { get; set; }

    public int VehiclesInWarehouse { get; set; }

    public int ReturnedVehicles { get; set; }

    public int AuctionedVehicles { get; set; }
}