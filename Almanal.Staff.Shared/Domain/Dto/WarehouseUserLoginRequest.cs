using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Shared.Domain.Dto;

public class WarehouseUserLoginRequest
{
    public string Email { get; set; }

    public string Password { get; set; }
}