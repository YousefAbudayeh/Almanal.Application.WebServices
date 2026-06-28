using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Almanal.Application.Common.Models;

public class ProductMaster
{
    [Key]
    public Guid MakerProductCode { get; set; }

    [ForeignKey(nameof(BrandMaster))]
    public Guid MakerBrandCode { get; set; }

    public string MakerProductNameEn { get; set; }

    public BrandMaster Brand { get; set; } = null!;
}