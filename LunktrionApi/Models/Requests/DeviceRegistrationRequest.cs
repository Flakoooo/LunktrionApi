namespace LunktrionApi.Models.Requests
{
    public class DeviceRegistrationRequest
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceManufacturer { get; set; } = string.Empty;
        public string OperatingSystemName { get; set; } = string.Empty;
    }
}
