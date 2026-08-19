using LunktrionApi.Models.DTO;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace LunktrionApi.Services
{
    public class RedisService(IDistributedCache cache)
    {
        private readonly IDistributedCache _cache = cache;
        private const string CPU_INFO_KEY_PREFIX = "device:cpu:";

        private readonly DistributedCacheEntryOptions redisOptions = new() 
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        private readonly JsonSerializerOptions jsonOptions = new() 
        { 
            PropertyNameCaseInsensitive = true 
        };

        private static string GetDeviceCPUInfoKey(string deviceId) => $"{CPU_INFO_KEY_PREFIX}{deviceId}";

        public async Task SetDeviceCPUInfoAsync(string deviceId, DeviceCPUInfoDTO info)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(info);

            await _cache.SetAsync(
                GetDeviceCPUInfoKey(deviceId),
                bytes,
                redisOptions
            );
        }

        public async Task<DeviceCPUInfoDTO?> GetDeviceCPUInfoAsync(string deviceId)
        {
            var bytes = await _cache.GetAsync(GetDeviceCPUInfoKey(deviceId));

            if (bytes is null || bytes.Length == 0)
                return null;

            return JsonSerializer.Deserialize<DeviceCPUInfoDTO>(bytes, jsonOptions);
        }
    }
}
