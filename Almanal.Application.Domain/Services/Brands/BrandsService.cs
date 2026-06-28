using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Factories;
using Almanal.Application.Common.Persistence;
using Almanal.Application.Common.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Brands;

public class BrandsService : IBrandsService
{
    private readonly IBrandMasterRepository brandRepository;

    public BrandsService(IBrandMasterRepository brandRepository)
    {
        this.brandRepository = brandRepository;
    }

    public async Task<Response<ICollection<BrandViewModel>>> GetBrands()
    {
        var brands = await this.brandRepository
            .GetQueryable()
            .OrderBy(x => x.MakerBrandNameEn)
            .ToListAsync();

        var vm = brands
            .Select(c => ViewModelFactory.Create(c))
            .ToList();

        return Response.Succeed<ICollection<BrandViewModel>>(vm);
    }
}