using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class HandoverLetter
{
    [Key]
    public Guid DeliveryOrderUid { get; set; }

    public DateTime ResponseDate { get; set; }

    public string LetterNumber { get; set; } = string.Empty;
}