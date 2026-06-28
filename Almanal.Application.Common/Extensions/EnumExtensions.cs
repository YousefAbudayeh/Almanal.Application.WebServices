using Almanal.Application.Common.Enums;
using Almanal.Application.Common.Resources;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Almanal.Application.Common.Extensions;

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        var displayAttribute = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .FirstOrDefault()?
            .GetCustomAttribute<DisplayAttribute>();

        return displayAttribute?.Name ?? enumValue.ToString();
    }

    public static string Localise(this Enum enumValue, string language = "")
    {
        FieldInfo? fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString());

        LocalizedDescriptionAttribute[] attributes = (LocalizedDescriptionAttribute[])fieldInfo
                                       .GetCustomAttributes(typeof(LocalizedDescriptionAttribute), false);

        if (string.IsNullOrWhiteSpace(language))
        {
            return attributes != null && attributes.Length > 0 ? attributes[0].Localise(Languages.En) + " / " + attributes[0].Localise(Languages.Ar)
                : enumValue.ToString();
        }

        return attributes != null && attributes.Length > 0 ? attributes[0].Localise(language) : enumValue.ToString();
    }
}