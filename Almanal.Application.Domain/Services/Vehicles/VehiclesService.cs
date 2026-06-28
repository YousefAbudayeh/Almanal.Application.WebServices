using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.Models;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Almanal.Application.Domain.Services.Vehicles;

public class VehiclesService : IVehiclesService
{
    private readonly ICustomerAccountRepository customerRepository;
    private readonly IVehicleInCustodyRepository vehicleRepository;
    private readonly IWarehouseEntryRepository warehouseEntryRepository;
    private readonly IWarehouseExitRepository warehouseExitRepository;
    private readonly QueryHelper queryHelper;

    public VehiclesService(ICustomerAccountRepository customerRepository, 
        IVehicleInCustodyRepository vehicleRepository, 
        IWarehouseExitRepository warehouseExitRepository, 
        IWarehouseEntryRepository warehouseEntryRepository,
        QueryHelper queryHelper)
    {
        this.customerRepository = customerRepository;
        this.vehicleRepository = vehicleRepository;
        this.warehouseEntryRepository = warehouseEntryRepository;
        this.warehouseExitRepository = warehouseExitRepository;
        this.queryHelper = queryHelper;
    }

    public async Task<Response<ICollection<VehicleListViewModel>>> FilterVehicles(string subject, VehicleFilterRequest request)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<ICollection<VehicleListViewModel>>("User not found.");
        }

        var query = this.vehicleRepository
            .GetQueryable()
            .Include(x => x.Product)
                .ThenInclude(x => x.Brand)
            .Include(x => x.CurrentWarehouse)
            .Include(x => x.FinanceCompany)
            .Include(x => x.AuctionCompany)
            .Where(x => x.CustomerAccountUid == customer.CustomerAccountUid);

        if (request.MakerProductCode.HasValue)
        {
            query = query.Where(x => x.MakerProductCode == request.MakerProductCode.Value);
        }

        if (request.CurrentWarehouseUid.HasValue)
        {
            query = query.Where(x => x.CurrentWarehouseUid == request.CurrentWarehouseUid.Value);
        }

        if (request.FinanceCoUid.HasValue)
        {
            query = query.Where(x => x.FinanceCoUid == request.FinanceCoUid.Value);
        }

        if (request.AuctionCoUid.HasValue)
        {
            query = query.Where(x => x.AuctionCoUid == request.AuctionCoUid.Value);
        }

        if (request.IsReturnedToLessee.HasValue)
        {
            query = query.Where(x => x.IsReturnedToLessee == request.IsReturnedToLessee.Value);
        }

        if (request.IsPurchasedByAuctionCo.HasValue)
        {
            query = query.Where(x => x.IsPurchasedByAuctionCo == request.IsPurchasedByAuctionCo.Value);
        }

        var vehicles = await query.ToListAsync();

        var vm = ViewModelFactory.Create(vehicles).ToList();

        return Response.Succeed<ICollection<VehicleListViewModel>>(vm);
    }

    public async Task<Response<ICollection<VehicleListViewModel>>> GetVehicles(string subject)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<ICollection<VehicleListViewModel>>("User not found.");
        }

        var vehicles = await this.vehicleRepository
            .GetQueryable()
            .Include(v => v.Product)
            .ThenInclude(v => v.Brand)
            .Include(v => v.CurrentWarehouse)
            .Include(v => v.FinanceCompany)
            .Include(v => v.AuctionCompany)
            .Where(v => v.CustomerAccountUid == customer.CustomerAccountUid)
            .ToListAsync();

        var vm = ViewModelFactory.Create(vehicles).ToList();

        return Response.Succeed<ICollection<VehicleListViewModel>>(vm);
    }

    public async Task<Response<VehicleDetailsViewModel>> GetVehicleDetails(string subject, Guid caseId)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<VehicleDetailsViewModel>("User not found.");
        }

        var vehicle = await this.vehicleRepository
            .GetQueryable()
            .Include(x => x.Product)
                .ThenInclude(x => x.Brand)
            .Include(x => x.CurrentWarehouse)
            .Include(x => x.FinanceCompany)
            .Include(x => x.AuctionCompany)
            .FirstOrDefaultAsync(x => x.CustomerAccountUid == customer.CustomerAccountUid && x.CaseId == caseId);

        if (vehicle == null)
        {
            return Response.Fail<VehicleDetailsViewModel>("Vehicle not found.");
        }

        var warehouseEntry = await this.warehouseEntryRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.CaseId == caseId);

        var warehouseExit = await this.warehouseExitRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.CaseId == caseId);

        var vm = ViewModelFactory.Create(vehicle, warehouseEntry, warehouseExit);

        return Response.Succeed<VehicleDetailsViewModel>(vm);
    }

    public async Task<Response<Guid>> AddVehicle(string subject, AddVehicleRequest request)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<Guid>("User not found.");
        }

        var vehicle = ModelFactory.Create(request, customer);

        await vehicleRepository.Add(vehicle);

        return Response.Succeed(vehicle.CaseId);
    }

    public async Task<Response<bool>> UpdateVehicle(string subject, Guid caseId, UpdateVehicleRequest request)
    {
        var customer = await this.queryHelper.GetCustomer(subject);

        if (customer == null)
        {
            return Response.Fail<bool>("User not found.");
        }

        var vehicle = await vehicleRepository
            .GetQueryable()
            .FirstOrDefaultAsync(x =>
                x.CustomerAccountUid == customer.CustomerAccountUid &&
                x.CaseId == caseId);

        if (vehicle == null)
        {
            return Response.Fail<bool>("Vehicle not found.");
        }

        vehicle.MakerProductCode = request.MakerProductCode;
        vehicle.CurrentWarehouseUid = request.CurrentWarehouseUid;
        vehicle.FinanceCoUid = request.FinanceCoUid;
        vehicle.AuctionCoUid = request.AuctionCoUid;
        vehicle.IsReturnedToLessee = request.IsReturnedToLessee;
        vehicle.IsPurchasedByAuctionCo = request.IsPurchasedByAuctionCo;

        await this.vehicleRepository.Update(vehicle);

        return Response.Succeed(true);
    }
}