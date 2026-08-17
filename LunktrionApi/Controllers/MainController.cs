using LunktrionApi.Models.Entities;
using LunktrionApi.Models.Requests;
using LunktrionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LunktrionApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MainController(MainService mainService) : ControllerBase
    {
        private readonly MainService _mainService = mainService;
    }
}
