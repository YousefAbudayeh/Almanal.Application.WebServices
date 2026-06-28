using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.Dto.Requests;

public class AddWarehouseExitRequest
{
    public Guid WarehouseUid { get; set; }

    public DateTime ExitDate { get; set; }

    public string? Remarks { get; set; }
}