using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class CustomerAccount
{
    [Key]
    public Guid CustomerAccountUid { get; set; }

    public Guid CustomerEstUid { get; set; }

    public string PhoneNumber { get; set; }

    public string CustomerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public CustomerAccountEstablishment Establishment { get; set; } = null!;

    public ICollection<VehicleInCustody> Vehicles { get; set; } = [];
}