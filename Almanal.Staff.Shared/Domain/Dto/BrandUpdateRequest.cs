namespace Almanal.Staff.Shared.Domain.Dto;

public class BrandUpdateRequest
{
    public Guid MakerBrandCode { get; set; }

    public string MakerBrandNameEn { get; set; } = string.Empty;
}