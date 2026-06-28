using Almanal.Application.Common.Dto.Responses;
using Almanal.Staff.Shared.Domain.Dto;
using Almanal.Staff.Shared.Domain.Dto.Staffs;
using Almanal.Staff.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Domain.Services.FinanceCompanies;

public interface IFinanceCompaniesService
{
    Task<Response<ICollection<FinanceCompanyViewModel>>> GetFinanceCompanies();

    Task<Response<FinanceCompanyViewModel>> GetFinanceCompany(Guid financeCoUid);

    Task<Response<Guid>> CreateFinanceCompany(StaffRequest staffRequest, FinanceCompanyCreateRequest request);

    Task<Response> UpdateFinanceCompany(StaffRequest staffRequest, FinanceCompanyUpdateRequest request);
}