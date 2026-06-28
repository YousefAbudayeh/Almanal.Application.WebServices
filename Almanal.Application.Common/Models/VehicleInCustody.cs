using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Almanal.Application.Common.Models;

public class VehicleInCustody
{
    [Key]
    public Guid CaseId { get; set; }

    [ForeignKey(nameof(ProductMaster))]
    public Guid MakerProductCode { get; set; }

    [ForeignKey(nameof(WarehouseMaster))]
    public Guid CurrentWarehouseUid { get; set; }

    [ForeignKey(nameof(CustomerAccount))]
    public Guid CustomerAccountUid { get; set; }

    [ForeignKey(nameof(FinanceCompany))]
    public Guid? FinanceCoUid { get; set; }

    [ForeignKey(nameof(AuctionCompany))]
    public Guid? AuctionCoUid { get; set; }

    public bool IsReturnedToLessee { get; set; }

    public bool IsPurchasedByAuctionCo { get; set; }

    public ProductMaster Product { get; set; } = null!;

    public WarehouseMaster CurrentWarehouse { get; set; } = null!;

    public CustomerAccount CustomerAccount { get; set; } = null!;

    public FinanceCompany? FinanceCompany { get; set; }

    public AuctionCompany? AuctionCompany { get; set; }
}