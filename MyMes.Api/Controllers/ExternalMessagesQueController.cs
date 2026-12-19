using Microsoft.AspNetCore.Mvc;
using MyMes.Core.Services.Interfaces;
using MyMes.Domain.Dtos.ExternalMessagesQue;

namespace MyMes.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalMessagesQueController(IExternalMessagesQueService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            var settings = await _service.GetSettings();
            return Ok(settings);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSettings([FromBody] ExternalMessagesQueSettingDto settings)
        {
            await _service.AddSettings(settings);
            return Created();
        }
    }
}
