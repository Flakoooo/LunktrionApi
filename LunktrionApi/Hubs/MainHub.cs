using LunktrionApi.Models.DTO;
using LunktrionApi.Models.Entities;
using LunktrionApi.Models.Requests;
using LunktrionApi.Models.Responses;
using LunktrionApi.Services;
using Microsoft.AspNetCore.SignalR;

namespace LunktrionApi.Hubs
{
    public class MainHub(
        DeviceRegistry deviceRegistry, 
        ILogger<MainHub> logger
    ) : Hub
    {
        private readonly DeviceRegistry _deviceRegistry = deviceRegistry;
        private readonly ILogger<MainHub> _logger = logger;

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var device = _deviceRegistry.Remove(Context.ConnectionId);
            if (device is not null)
            {
                await Clients.All.SendAsync("DeviceOffline", device.DeviceId);

                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation(
                        "Устройство {DeviceId} отключено",
                        device.DeviceId
                    );
                }
            }
            else
            {
                if (_logger.IsEnabled(LogLevel.Warning))
                {
                    _logger.LogWarning(
                        "Неизвестное устройство было отключено, Id соединения {ConnectionId}",
                        Context.ConnectionId
                    );
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        private async Task ExecuteErrorMessage(string targetDeviceId)
        {
            await Clients.Caller.SendAsync("Error", $"Устройство {targetDeviceId} не в сети");

            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Устройство {TargetDeviceId} не в сети", targetDeviceId);
            }
        }

        // ОТПРАВКА СООБЩЕНИЙ КЛИЕНТАМ

        /// <summary>
        /// Регистрационный метод для устройств. Необходимо его вызвать для уведомления всех о новом устрйостве в системе
        /// </summary>
        /// <param name="device">Регистрируемый девайс, который подключается к системе</param>
        /// <returns></returns>
        public async Task RegisterDevice(DeviceRegistrationRequest device)
        {
            if (_deviceRegistry.Register(device, Context.ConnectionId))
            {
                await Clients.All.SendAsync(
                    "DeviceOnline", 
                    new DeviceIdentityDTO(
                        device.DeviceId, 
                        device.DeviceName, 
                        device.DeviceManufacturer, 
                        device.OperatingSystemName
                    )
                );

                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Устройство {DeviceId} подключено", device.DeviceId);
                }

                return;
            }

            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Устройство {DeviceId} не удалось подключить", device.DeviceId);
            }
        }

        /// <summary>
        /// Метод для запроса краткой информации о устройстве (CPU, GPU, RAM и память)
        /// </summary>
        /// <param name="targetDeviceId">Id устройства, у которого запрашивается информация</param>
        /// <returns></returns>
        public async Task RequestDeviceInfo(DeviceInfoRequest request)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(request.TargetDeviceId);
            if (targetDevice is null)
            {
                await ExecuteErrorMessage(request.TargetDeviceId);
                return;
            }

            var cachedInfo = await _deviceRegistry.TryGetCachedDeviceInfoAsync(request.TargetDeviceId);
            if (cachedInfo is not null)
            {
                await Clients.Caller.SendAsync(
                    "DeviceInfoReceived", 
                    new DeviceInfoResponse(cachedInfo, request.TargetDeviceId, request.RequestorDeviceId)
                );

                if (_logger.IsEnabled(LogLevel.Information))
                    _logger.LogInformation("Запрошеная информация о устройстве {TargetDeviceId} получена из кэша", request.TargetDeviceId);

                return;
            }

            await Clients.Client(targetDevice.ConnectionId).SendAsync(
                "CollectAndSendInfo",
                request
            );

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Запрошена информация о устройстве {TargetDeviceId}", request.TargetDeviceId);
        }

        /// <summary>
        /// Метод для выполнения команды на требуемом устройстве
        /// </summary>
        /// <param name="targetDeviceId">Id устройства, у которого нужно выполнить команду</param>
        /// <param name="command">Команда, которая должна выполнить на устройстве</param>
        /// <returns></returns>
        public async Task RequestDeviceCommand(DeviceExecuteCommandRequest request)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(request.TargetDeviceId);
            if (targetDevice is null)
            {
                await ExecuteErrorMessage(request.TargetDeviceId);
                return;
            }

            await Clients.Client(targetDevice.ConnectionId).SendAsync(
                "ExecuteCommand",
                request
            );

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Запрошен вызов команды на устройстве {TargetDeviceId}", request.TargetDeviceId);
        }

        public async Task RequestBrowseDirectory(string targetDeviceId, string path)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(targetDeviceId);
            if (targetDevice is null)
            {
                await ExecuteErrorMessage(targetDeviceId);
                return;
            }

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("BrowseDirectory", path, Context.ConnectionId);
        }

        // ПОЛУЧЕНИЕ ОТВЕТА ОТ КЛИЕНТА

        /// <summary>
        /// Метод возвращающий краткую информацию о устройстве
        /// </summary>
        /// <param name="response">Информация, которую собрало устройство</param>
        /// <returns></returns>
        public async Task ReceiveDeviceInfo(DeviceInfoResponse response)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(response.RequestorDeviceId);
            if (targetDevice is null)
            {
                await ExecuteErrorMessage(response.RequestorDeviceId);
                return;
            }

            await _deviceRegistry.SetDeviceInfoInCacheAsync(response.TargetDeviceId, response.Info);

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("DeviceInfoReceived", response);

            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation(
                    "Информация о устройстве {TargetDeviceId} была отправлена устройству {RequestorDeviceId}",
                    response.TargetDeviceId, response.RequestorDeviceId
                );
            }
        }

        /// <summary>
        /// Метод возвращающий результат выполненной команды на устройстве
        /// </summary>
        /// <param name="response">Результат выполненой команды на устройстве</param>
        /// <returns></returns>
        public async Task ReceiveCommandResult(DeviceExecuteCommandResponse response)
        {
            var targetDevice = _deviceRegistry.GetActiveDeviceByDeviceId(response.RequestorDeviceId);
            if (targetDevice is null)
            {
                await ExecuteErrorMessage(response.RequestorDeviceId);
                return;
            }

            await Clients.Client(targetDevice.ConnectionId)
                .SendAsync("CommandResult", response);
        }

        public Task ReceiveBrowseResult(List<FileSystemEntry> entries, string requestorConnectionId)
        {
            return Clients.Client(requestorConnectionId)
                .SendAsync("BrowseResult", entries);
        }
    }
}
