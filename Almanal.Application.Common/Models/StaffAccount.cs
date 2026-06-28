using Almanal.Application.Common.Models.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class StaffAccount
{
    [Key]
    public Guid StaffAccountUid { get; set; }

    public string Email { get; set; }

    public string StaffNo { get; set; } = string.Empty;

    public string StaffNameAr { get; set; } = string.Empty;

    public StaffRoleType StaffRoleType { get; set; } = StaffRoleType.Admin;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public ICollection<CustomerAccountPassword> CustomerPasswords { get; set; } = [];
}