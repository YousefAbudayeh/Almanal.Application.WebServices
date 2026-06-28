using System.ComponentModel.DataAnnotations;

namespace Almanal.Application.Common.Models.Auctions.Models;

public sealed class AuctionCoVehiclePurchaseRequest
{
    [Key]
    public Guid Id { get; set; }

    public Guid PurchaseRequestNumber { get; set; }

    public Guid FinanceCompanyUid { get; set; }

    public Guid CaseId { get; set; }

    public Guid AuctionCompanyUid { get; set; }

    public FinanceCompany FinanceCompany { get; set; } = null!;

    public AuctionCompany AuctionCompany { get; set; } = null!;

    public VehicleInCustody Vehicle { get; set; } = null!;
}