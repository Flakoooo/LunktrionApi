namespace LunktrionApi.Models.DTO
{
    public record class DeviceRAMInfoDTO(
        ulong Size,
        ulong AvailableSize,
        string Type,
        uint Speed
    );
}
