using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.Warehouses;

public interface IWarehousesService
{
    Task<Response<ICollection<WarehouseViewModel>>> GetWarehouses(StaffRequest staffRequest);
    Task<Response<Guid>> CreateWarehouse(StaffRequest staffRequest, WarehouseCreateRequest request);
}