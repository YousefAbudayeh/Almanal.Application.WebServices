using System.ComponentModel.DataAnnotations;

namespace Almanal.Application.Common.Models.Fees.Models;

public sealed class DuesAndFeesCalculation
{
    [Key]
    public Guid CalculationRequestUid { get; set; }

    public DateTime ResponseDateTime { get; set; }

    public string ChargeCode { get; set; } = string.Empty;

    public string ChargeDescription { get; set; } = string.Empty;

    public DuesAndFeesRequest Request { get; set; } = null!;
}