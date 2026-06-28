using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class FinanceCompany
{
    [Key]
    public Guid FinanceCoUid { get; set; }

    public string FinanceCoCr { get; set; } = string.Empty;

    public string FinanceCoName { get; set; } = string.Empty;

    public ICollection<VehicleInCustody> Vehicles { get; set; } = [];
}