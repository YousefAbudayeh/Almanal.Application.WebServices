using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.Products;

public interface IProductsService
{
    Task<Response<ICollection<ProductViewModel>>> GetProducts();

    Task<Response<ICollection<ProductViewModel>>> GetProducts(Guid makerBrandCode);
}