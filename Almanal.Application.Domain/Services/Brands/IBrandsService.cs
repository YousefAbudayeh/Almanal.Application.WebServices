using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;

namespace Almanal.Application.Domain.Services.Brands;

public interface IBrandsService
{
    Task<Response<ICollection<BrandViewModel>>> GetBrands();
}