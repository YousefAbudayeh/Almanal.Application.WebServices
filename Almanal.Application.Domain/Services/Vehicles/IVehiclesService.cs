using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models;
using Almanal.Application.Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Vehicles;

public interface IVehiclesService
{
    Task<Response<ICollection<VehicleListViewModel>>> FilterVehicles(string subject, VehicleFilterRequest request);
    Task<Response<ICollection<VehicleListViewModel>>> GetVehicles(string subject);
    Task<Response<VehicleDetailsViewModel>> GetVehicleDetails(string subject, Guid caseId);
    Task<Response<Guid>> AddVehicle(string subject, AddVehicleRequest request);
    Task<Response<bool>> UpdateVehicle(string subject, Guid caseId, UpdateVehicleRequest request);
}