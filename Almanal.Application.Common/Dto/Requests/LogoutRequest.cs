namespace Almanal.Application.Common.Dto.Requests;

public class LogoutRequest
{
    //[Required] // todo; uncomment & remove nullable
    public string? DeviceUid { get; set; }
}