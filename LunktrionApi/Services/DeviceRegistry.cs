using LunktrionApi.Models.DTO;
using LunktrionApi.Models.Entities;
using LunktrionApi.Models.Requests;
using System.Collections.Concurrent;

namespace LunktrionApi.Services
{
    public class DeviceRegistry
    {
        /// <summary>
        /// Все устройства, которые когда либо подключались
        /// </summary>
        private readonly ConcurrentDictionary<string, DeviceIdentity> _allDevices = new();

        /// <summary>
        /// Активные устройства в данный момент подключения
        /// </summary>
        private readonly ConcurrentDictionary<string, ActiveDevice> _activeDevices = new();

        public bool Register(DeviceRegistration device, string connectionId)
        {
            if (!_allDevices.ContainsKey(device.DeviceId))
            {
                var newIdentity = new DeviceIdentity 
                {
                    DeviceId = device.DeviceId,
                    DeviceName = device.DeviceName,
                    DeviceManufacturer = device.DeviceManufacturer,
                    OperatingSystemName = device.OperatingSystemName
                };

                _allDevices.TryAdd(device.DeviceId, newIdentity);
            }

            var existingActiveDevice = _activeDevices.Values.FirstOrDefault(d => d.DeviceId.Equals(device.DeviceId));
            if (existingActiveDevice is not null)
                _activeDevices.TryRemove(existingActiveDevice.ConnectionId, out _);

            var newActiveDevice = new ActiveDevice 
            { 
                DeviceId = device.DeviceId,
                DeviceName = device.DeviceName,
                DeviceManufacturer = device.DeviceManufacturer,
                OperatingSystemName= device.OperatingSystemName,
                ConnectedAt = DateTime.Now,
                ConnectionId = connectionId
            };

            _activeDevices.TryAdd(connectionId, newActiveDevice);

            return true;
        }

        public ActiveDevice? Remove(string connectionId)
        {
            _activeDevices.TryRemove(connectionId, out var device);
            return device;
        }

        public IReadOnlyCollection<DeviceIdentityDTO> GetAllDevices() 
            => _allDevices.Values.Select(d => new DeviceIdentityDTO 
            { 
                DeviceId = d.DeviceId,
                DeviceName = d.DeviceName,
                DeviceManufacturer = d.DeviceManufacturer,
                OperatingSystemName = d.OperatingSystemName
            })
            .ToList().AsReadOnly();

        public IReadOnlyCollection<DeviceIdentityDTO> GetAllAcitveDevices()
            => _activeDevices.Values.Select(d => new DeviceIdentityDTO
            {
                DeviceId = d.DeviceId,
                DeviceName = d.DeviceName,
                DeviceManufacturer = d.DeviceManufacturer,
                OperatingSystemName = d.OperatingSystemName
            })
            .ToList().AsReadOnly();

        public DeviceIdentity? GetDeviceByDeviceId(string targetDeviceId)
            => _allDevices.GetValueOrDefault(targetDeviceId);

        public ActiveDevice? GetActiveDeviceByDeviceId(string targetDeviceId)
            => _activeDevices.Values.FirstOrDefault(d => d.DeviceId.Equals(targetDeviceId));
    }
}
