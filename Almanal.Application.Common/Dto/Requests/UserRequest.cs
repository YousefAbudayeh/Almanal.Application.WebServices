namespace Almanal.Application.Common.Dto.Requests;

public class UserRequest : EmailBasedRequest
{
    public string Id { get; set; }

    public string DeviceType { get; init; }

    public string DeviceUid { get; init; }

    public string Language { get; init; }
}