using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class BrandMaster
{
    [Key]
    public Guid MakerBrandCode { get; set; }

    public string MakerBrandNameEn { get; set; } = string.Empty;

    public ICollection<ProductMaster> Products { get; set; } = [];
}