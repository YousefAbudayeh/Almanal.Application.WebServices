namespace Almanal.Application.Common.Resources;

using Almanal.Application.Common.Enums;
using System.ComponentModel;
using System.Resources;

public class LocalizedDescriptionAttribute : DescriptionAttribute
{
    private readonly ResourceManager resourceManager;
    private readonly string resourceKey;

    public LocalizedDescriptionAttribute(string resourceKey, Type resourceType)
    {
        this.resourceManager = new ResourceManager(resourceType);
        this.resourceKey = resourceKey;
    }

    public override string Description
    {
        get
        {
            string description = this.resourceManager.GetString(this.resourceKey);

            return string.IsNullOrWhiteSpace(description) ? $"{resourceKey}" : description;
        }
    }

    public string Localise(string language)
    {
        if (language == Languages.En)
        {
            return resourceKey;
        }

        return Description;
    }

}