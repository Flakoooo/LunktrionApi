using LunktrionApi.Models.DTO;

namespace LunktrionApi.Models.Responses
{
    public record class DeviceInfoResponse(
        DeviceInfoDTO Info, 
        string TargetDeviceId,
        string RequestorDeviceId
    );
}
