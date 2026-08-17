namespace LunktrionApi.Models.Entities
{
    public class ActiveDevice : DeviceIdentity
    {
        public string ConnectionId { get; set; } = string.Empty;
        public DateTime ConnectedAt { get; set; } = DateTime.Now;

        public override int GetHashCode()
            => DeviceId.GetHashCode();

        public override bool Equals(object? obj)
            => obj is ActiveDevice dbi && dbi.DeviceId.Equals(DeviceId);
    }
}
