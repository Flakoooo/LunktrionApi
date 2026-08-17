namespace LunktrionApi.Models.DTO
{
    public class DeviceIdentityDTO
    {
        public required string DeviceId { get; init; }
        public required string DeviceName { get; init; }
        public required string OperatingSystemName { get; init; }
        public required string DeviceManufacturer { get; init; }
    }
}
