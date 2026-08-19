namespace LunktrionApi.Models.DTO
{
    public record class DeviceDriveInfoDTO(
        uint DriversCount,
        ulong TotalSize,
        ulong AvailableSize
    );
}
