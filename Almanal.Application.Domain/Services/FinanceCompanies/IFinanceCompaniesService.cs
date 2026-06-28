using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Domain.Services.FinanceCompanies;

public interface IFinanceCompaniesService
{
    Task<Response<ICollection<FinanceCompanyViewModel>>> GetFinanceCompanies();
}