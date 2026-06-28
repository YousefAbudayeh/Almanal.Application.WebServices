using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.Dto.Requests
{
    public class AddWarehouseEntryRequest
    {
        public Guid WarehouseUid { get; set; }

        public DateTime EntryDate { get; set; }

        public string? Remarks { get; set; }
    }
}