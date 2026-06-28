namespace Almanal.Application.Common.ViewModels;

public class ProductViewModel
{
    public Guid MakerProductCode { get; set; }

    public Guid MakerBrandCode { get; set; }

    public string MakerBrandNameEn { get; set; } = string.Empty;

    public string MakerProductNameEn { get; set; } = string.Empty;
}