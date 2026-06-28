using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Almanal.Application.Common.Models;

public class CustomerAccountPassword
{
    [Key]
    public Guid PasswordUid { get; set; }

    public Guid CustomerAccountUid { get; set; }

    public Guid? StaffAccountUid { get; set; }

    public Guid? WarehouseAccountUid { get; set; }

    public string Password { get; set; }

    public string Salt { get; set; }

    public DateTime ExpiryDate { get; set; }

    public DateTime UsedAt { get; set; }

    public bool IsUsed { get; set; }

    public CustomerAccount CustomerAccount { get; set; } = null!;

    public StaffAccount? StaffAccount { get; set; }

    public WarehouseUser? WarehouseUser { get; set; }
}