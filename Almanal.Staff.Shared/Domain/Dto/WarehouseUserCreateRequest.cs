using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Shared.Domain.Dto;

public class WarehouseUserCreateRequest
{
    public Guid WarehouseUid { get; set; }

    public string FullName { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;

    public string Password { get; set; } = null!;
}