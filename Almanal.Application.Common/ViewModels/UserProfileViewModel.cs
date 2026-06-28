using System;
using System.Collections.Generic;
using System.Text;

namespace Almanal.Application.Common.ViewModels;

public class UserProfileViewModel
{
    public Guid CustomerAccountUid { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public Guid EstablishmentUid { get; set; }

    public string EstablishmentName { get; set; } = string.Empty;
}