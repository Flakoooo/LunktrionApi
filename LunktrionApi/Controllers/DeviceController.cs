using LunktrionApi.Models.DTO;
using LunktrionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LunktrionApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DeviceController(DeviceRegistry deviceRegistry) : ControllerBase
    {
        private readonly DeviceRegistry _deviceRegistry = deviceRegistry;

        [HttpGet()]
        public async Task<ActionResult<IReadOnlyCollection<DeviceIdentityDTO>>> GetAllDevices()
        {
            var devices = _deviceRegistry.GetAllDevices();

            return Ok(devices);
        }
    }
}
