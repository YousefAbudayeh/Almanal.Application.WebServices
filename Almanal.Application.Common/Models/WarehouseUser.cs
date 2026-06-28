using Almanal.Application.Common.Models;
using Almanal.Application.Common.Models.Admin;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class WarehouseUser
{
    [Key]
    public Guid WarehouseUserId { get; set; }

    [ForeignKey(nameof(WarehouseMaster))]
    public Guid WarehouseUid { get; set; }

    public string StaffNameAr { get; set; } = string.Empty;

    public string Email { get; set; }

    public StaffRoleType StaffRoleType { get; set; } = StaffRoleType.WarehouseUser;

    public ICollection<CustomerAccountPassword> CustomerPasswords { get; set; } = [];
}