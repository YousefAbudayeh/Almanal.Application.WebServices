using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Helpers;
using Almanal.Application.Common.Models;

namespace Tire.Zone.Hub.Common.Factories;

public static class IdentityModelFactory
{
    #region User creation

    public static CustomerAccountEstablishment CreateUser(RegistrationRequest request)
    {
        var now = DateTime.UtcNow;

        return new CustomerAccountEstablishment
        {
            CustomerEstUid = Generator.CreateV7Guid(),
            PhoneNumber = request.Phone.ToLower().Trim(),
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public static CustomerAccountPassword CreatePassword(Guid customerAccountUid, string password)
    {
        var (salt, hash) = PasswordHasher.Generate(password);

        return new CustomerAccountPassword
        {
            PasswordUid = Generator.CreateV7Guid(),
            CustomerAccountUid = customerAccountUid,
            Password = hash,
            Salt = salt,
            ExpiryDate = DateTime.UtcNow.AddYears(100),
            IsUsed = false
        };
    }

    #endregion
}