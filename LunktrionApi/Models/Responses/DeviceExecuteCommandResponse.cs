namespace LunktrionApi.Models.Responses
{
    public record class DeviceExecuteCommandResponse(
        string Output,
        string TargetDeviceId,
        string RequestorDeviceId
    );
}
