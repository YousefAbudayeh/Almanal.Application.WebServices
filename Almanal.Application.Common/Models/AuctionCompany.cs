using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class AuctionCompany
{
    [Key]
    public Guid Id { get; set; }

    public Guid AuctionCoUid { get; set; }

    public string AuctionCoCr { get; set; } = string.Empty;

    public string AuctionCoName { get; set; } = string.Empty;

    public ICollection<VehicleInCustody> Vehicles { get; set; } = [];
}