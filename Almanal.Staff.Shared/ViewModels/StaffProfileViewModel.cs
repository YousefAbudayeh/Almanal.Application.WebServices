using Almanal.Application.Common.Models.Admin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Staff.Shared.ViewModels;

public class StaffProfileViewModel
{
    public Guid StaffAccountUid { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string EmailAddress { get; set; } = string.Empty;

    public string MobileNumber { get; set; } = string.Empty;

    public string EmployeeNumber { get; set; } = string.Empty;

    public StaffRoleType StaffRoleType { get; set; }

    public bool IsActive { get; set; }
}