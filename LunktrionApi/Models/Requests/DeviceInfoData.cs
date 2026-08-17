namespace LunktrionApi.Models.Requests
{
    public class DeviceInfoData
    {
        public string CPULoad { get; set; } = string.Empty;
        public string RAMLoad { get; set; } = string.Empty;
        public string CPUTemp { get; set; } = string.Empty;
        public string GPUTemp { get; set; } = string.Empty;
        public string FreeSpace { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
    }
}
