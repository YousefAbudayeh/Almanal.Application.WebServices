using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;

namespace Almanal.Staff.Domain.Services.Products;

public interface IProductsService
{
    Task<Response<ICollection<ProductViewModel>>> GetProducts();

    Task<Response<ProductViewModel>> GetProduct(Guid makerProductCode);

    Task<Response<Guid>> CreateProduct(StaffRequest staffRequest, ProductCreateRequest request);

    Task<Response> UpdateProduct(StaffRequest staffRequest, ProductUpdateRequest request);
}