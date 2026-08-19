namespace LunktrionApi.Models.DTO
{
    public record class DeviceCPUInfoDTO(
        string Name, 
        uint NumberOfCores, 
        uint NumberOfLogicalProcessors, 
        uint CurrentClockSpeed, 
        uint MaxClockSpeed
    );
}
