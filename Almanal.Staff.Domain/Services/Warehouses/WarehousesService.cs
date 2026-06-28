using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Models.Admin;
using Almanal.Staff.Domain.Factories;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.Warehouses;

public class WarehousesService : IWarehousesService
{
    private readonly IWarehouseMasterRepository warehouseMasterRepository;
    private readonly IStaffAccountRepository staffAccountRepository;
    public WarehousesService(IWarehouseMasterRepository warehouseMasterRepository, IStaffAccountRepository staffAccountRepository)
    {
        this.warehouseMasterRepository = warehouseMasterRepository;
        this.staffAccountRepository = staffAccountRepository;
    }

    public async Task<Response<ICollection<WarehouseViewModel>>> GetWarehouses(StaffRequest staffRequest)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff == null)
        {
            return Response.Fail<ICollection<WarehouseViewModel>>("Staff account not found.");
        }

        var warehouses = await this.warehouseMasterRepository
            .GetQueryable()
            .OrderBy(x => x.WarehouseName)
            .ToListAsync();

        var vm = warehouses.Select(ViewModelFactory.Create).ToList();

        return Response.Succeed<ICollection<WarehouseViewModel>>(vm);
    }

    public async Task<Response<Guid>> CreateWarehouse(StaffRequest staffRequest, WarehouseCreateRequest request)
    {
        var staff = await this.staffAccountRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Email == staffRequest.Email);

        if (staff == null)
        {
            return Response.Fail<Guid>("Staff account not found.");
        }

        if (staff.StaffRoleType != StaffRoleType.Admin)
        {
            return Response.Fail<Guid>("You are not authorized to create warehouses.");
        }

        var warehouseExists = await this.warehouseMasterRepository
            .GetQueryable()
            .AnyAsync(x => x.WarehouseName == request.WarehouseName);

        if (warehouseExists)
        {
            return Response.Fail<Guid>("Warehouse already exists.");
        }

        var warehouse = DomainModelFactory.Create(request);

        await this.warehouseMasterRepository.Add(warehouse);

        return Response.Succeed(warehouse.WarehouseUid);
    }
}