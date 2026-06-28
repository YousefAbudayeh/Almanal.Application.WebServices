using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class CollectionReceipt
{
    [Key]
    public Guid Id { get; set; }

    public Guid CalculationReqUid { get; set; }

    public DateTime ResponseDate { get; set; }

    public string Receipt1 { get; set; } = string.Empty;

    public string Receipt2 { get; set; } = string.Empty;
}