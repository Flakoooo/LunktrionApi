namespace LunktrionApi.Models.DTO
{
    public record class DeviceInfoDTO(
        DeviceCPUInfoDTO CPUInfo,
        DeviceGPUInfoDTO GPUInfo,
        DeviceRAMInfoDTO RAMInfo,
        DeviceDriveInfoDTO DriveInfo
    );
}