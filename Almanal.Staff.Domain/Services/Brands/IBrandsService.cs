using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.Brands;

public interface IBrandsService
{
    Task<Response<ICollection<BrandViewModel>>> GetBrands();

    Task<Response<BrandViewModel>> GetBrand(Guid makerBrandCode);

    Task<Response<Guid>> CreateBrand(StaffRequest staffRequest, BrandCreateRequest request);

    Task<Response> UpdateBrand(StaffRequest staffRequest, BrandUpdateRequest request);
}