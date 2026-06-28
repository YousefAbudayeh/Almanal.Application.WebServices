using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Shared.Domain.Dto;

public class ProductUpdateRequest
{
    public Guid MakerProductCode { get; set; }

    public Guid MakerBrandCode { get; set; }

    public string MakerProductNameEn { get; set; }
}