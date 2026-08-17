using LunktrionApi.Models.DTO;
using LunktrionApi.Models.Entities;
using LunktrionApi.Models.Requests;
using LunktrionApi.Services;
using Microsoft.AspNetCore.SignalR;

namespace LunktrionApi.Hubs
{
    public class MainHub(DeviceRegistry deviceRegistry) : Hub
    {
        private readonly DeviceRegistry _deviceRegistry = deviceRegistry;

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var device = _deviceRegistry.Remove(Context.ConnectionId);
            if (device is not null)
                await Clients.All.SendAsync("DeviceOffline", device.DeviceId);

            await base.OnDisconnectedAsync(exception);
        }

        public async Task RegisterDevice(DeviceRegistration device)
        {
            if (_deviceRegistry.Register(device, Context.ConnectionId))
            {
                await Clients.All.SendAsync("DeviceOnline", new DeviceIdentityDTO
                {
                    DeviceId = device.DeviceId,
                    DeviceName = device.DeviceName,
                    DeviceManufacturer = device.DeviceManufacturer,
                    OperatingSystemName = device.OperatingSystemName
                });
            }            
        }

        public async Task RequestDeviceInfo(string targetDeviceId)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(targetDeviceId);
            if (targetDevice is null)
            {
                await Clients.Caller.SendAsync("Error", $"Устройство '{targetDeviceId}' не в сети");
                return;
            }

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("CollectAndSendInfo", Context.ConnectionId);
        }

        public async Task RequestDeviceCommand(string targetDeviceId, string command)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(targetDeviceId);
            if (targetDevice is null)
            {
                await Clients.Caller.SendAsync("Error", $"Устройство '{targetDeviceId}' не в сети");
                return;
            }

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("ExecuteCommand", command, Context.ConnectionId);
        }

        public async Task RequestBrowseDirectory(string targetDeviceId, string path)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(targetDeviceId);
            if (targetDevice is null)
            {
                await Clients.Caller.SendAsync("Error", $"Устройство '{targetDeviceId}' не в сети");
                return;
            }

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("BrowseDirectory", path, Context.ConnectionId);
        }

        public async Task ReturnDeviceInfo(DeviceInfoData data, string requestorConnectionId)
        {
            await Clients.Client(requestorConnectionId).SendAsync("DeviceInfoReceived", data);
        }

        public async Task ReturnCommandResult(string output, string requestorConnectionId)
        {
            await Clients.Client(requestorConnectionId)
                .SendAsync("CommandResult", output);
        }

        public Task ReturnBrowseResult(List<FileSystemEntry> entries, string requestorConnectionId)
        {
            return Clients.Client(requestorConnectionId).SendAsync("BrowseResult", entries);
        }
    }
}
