namespace LunktrionApi.Models.Requests
{
    public class GetDeviceInfoRequest
    {
        public required string Sender { get; set; }
        public required string Device { get; set; }
    }
}
