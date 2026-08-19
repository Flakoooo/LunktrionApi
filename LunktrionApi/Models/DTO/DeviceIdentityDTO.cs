namespace LunktrionApi.Models.DTO
{
    public record class DeviceIdentityDTO(
        string DeviceId, 
        string DeviceName, 
        string OperatingSystemName, 
        string DeviceManufacturer
    );
}
