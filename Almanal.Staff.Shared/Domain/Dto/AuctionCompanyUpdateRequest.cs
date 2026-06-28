using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Shared.Domain.Dto;

public class AuctionCompanyUpdateRequest
{
    public Guid AuctionCoUid { get; set; }

    public string AuctionCompanyName { get; set; } = string.Empty;
}