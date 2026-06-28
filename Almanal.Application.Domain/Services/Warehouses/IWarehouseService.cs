using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Warehouses
{
    public interface IWarehouseService
    {
        Task<Response<ICollection<WarehouseViewModel>>> GetWarehouses();
        Task<Response<WarehouseEntryViewModel>> GetWarehouseEntry(string subject, Guid caseId);
        Task<Response<WarehouseExitViewModel>> GetWarehouseExit(string subject, Guid caseId);
        Task<Response<bool>> AddWarehouseEntry(string subject, Guid caseId, AddWarehouseEntryRequest request);
        Task<Response<bool>> AddWarehouseExit(string subject, Guid caseId, AddWarehouseExitRequest request);
    }
}
