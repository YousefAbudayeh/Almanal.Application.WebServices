using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class CustomerAccountEstablishment
{
    [Key]
    public Guid CustomerEstUid { get; set; }

    public string EstablishmentNameEn { get; set; } = string.Empty;

    public string PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = [];
}