using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Warehouses;

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseEntryRepository warehouseEntryRepository;
    private readonly IWarehouseExitRepository warehouseExitRepository;
    private readonly IWarehouseMasterRepository warehouseMasterRepository;
    private readonly IVehicleInCustodyRepository vehicleRepository;
    private readonly QueryHelper queryHelper;

    public WarehouseService(IWarehouseEntryRepository warehouseEntryRepository, IWarehouseExitRepository warehouseExitRepository, IVehicleInCustodyRepository vehicleRepository, QueryHelper queryHelper, IWarehouseMasterRepository warehouseMasterRepository)
    {
        this.warehouseEntryRepository = warehouseEntryRepository;
        this.warehouseExitRepository = warehouseExitRepository;
        this.vehicleRepository = vehicleRepository;
        this.queryHelper = queryHelper;
        this.warehouseMasterRepository = warehouseMasterRepository;
    }

    public async Task<Response<ICollection<WarehouseViewModel>>> GetWarehouses()
    {
        var warehouses = await this.warehouseMasterRepository
            .GetQueryable()
            .OrderBy(x => x.WarehouseName)
            .ToListAsync();

        var vm = warehouses
            .Select(ViewModelFactory.Create)
            .ToList();

        return Response.Succeed<ICollection<WarehouseViewModel>>(vm);
    }

    public async Task<Response<WarehouseEntryViewModel>> GetWarehouseEntry(string subject, Guid caseId)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<WarehouseEntryViewModel>("User not found.");
        }

        var vehicle = await this.vehicleRepository
            .GetQueryable()
            .AnyAsync(x =>
                x.CustomerAccountUid == customer.CustomerAccountUid &&
                x.CaseId == caseId);

        if (!vehicle)
        {
            return Response.Fail<WarehouseEntryViewModel>("Vehicle not found.");
        }

        var entry = await this.warehouseEntryRepository
            .GetQueryable()
            .Include(x => x.Warehouse)
            .FirstOrDefaultAsync(x => x.CaseId == caseId);

        if (entry == null)
        {
            return Response.Fail<WarehouseEntryViewModel>("Warehouse entry not found.");
        }

        var vm = ViewModelFactory.Create(entry);

        return Response.Succeed<WarehouseEntryViewModel>(vm);
    }

    public async Task<Response<WarehouseExitViewModel>> GetWarehouseExit(string subject, Guid caseId)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<WarehouseExitViewModel>("User not found.");
        }

        var exists = await this.vehicleRepository
            .GetQueryable()
            .AnyAsync(x =>
                x.CustomerAccountUid == customer.CustomerAccountUid &&
                x.CaseId == caseId);

        if (!exists)
        {
            return Response.Fail<WarehouseExitViewModel>("Vehicle not found.");
        }

        var exit = await this.warehouseExitRepository
            .GetQueryable()
            .Include(x => x.Warehouse)
            .FirstOrDefaultAsync(x => x.CaseId == caseId);

        if (exit == null)
        {
            return Response.Fail<WarehouseExitViewModel>("Warehouse exit not found.");
        }

        var vm = ViewModelFactory.Create(exit);

        return Response.Succeed(vm);
    }

    public async Task<Response<bool>> AddWarehouseEntry(string subject, Guid caseId, AddWarehouseEntryRequest request)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<bool>("User not found.");
        }

        var vehicle = await this.vehicleRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.CustomerAccountUid == customer.CustomerAccountUid && x.CaseId == caseId);

        if (vehicle == null)
        {
            return Response.Fail<bool>("Vehicle not found.");
        }

        var warehouseEntry = ModelFactory.Create(caseId, request);

        await this.warehouseEntryRepository.Add(warehouseEntry);

        return Response.Succeed(true);
    }

    public async Task<Response<bool>> AddWarehouseExit(string subject, Guid caseId, AddWarehouseExitRequest request)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<bool>("User not found.");
        }

        var vehicle = await this.vehicleRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.CustomerAccountUid == customer.CustomerAccountUid && x.CaseId == caseId);

        if (vehicle == null)
        {
            return Response.Fail<bool>("Vehicle not found.");
        }

        var warehouseExit = ModelFactory.Create(caseId, request);

        await this.warehouseExitRepository.Add(warehouseExit);

        return Response.Succeed(true);
    }
}