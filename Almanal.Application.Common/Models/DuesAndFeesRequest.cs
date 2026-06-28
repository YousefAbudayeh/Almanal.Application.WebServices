using System.ComponentModel.DataAnnotations;

namespace Almanal.Application.Common.Models.Fees.Models;

public sealed class DuesAndFeesRequest
{
    [Key]
    public Guid CalculationRequestUid { get; set; }

    public DateTime RequestDateTime { get; set; }

    public Guid CaseId { get; set; }

    public VehicleInCustody Vehicle { get; set; } = null!;

    public ICollection<DuesAndFeesCalculation> Calculations { get; set; } = [];
}