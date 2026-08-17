namespace LunktrionApi.Models.Entities
{
    public class DeviceIdentity
    {
        public required string DeviceId { get; set; }
        public required string DeviceName { get; set; }
        public required string OperatingSystemName { get; set; }
        public required string DeviceManufacturer { get; set; }

        public override int GetHashCode()
            => DeviceId.GetHashCode();

        public override bool Equals(object? obj)
            => obj is DeviceIdentity dbi && dbi.DeviceId.Equals(DeviceId);
    }
}
