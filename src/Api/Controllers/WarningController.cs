using Application.Dtos.Warnings;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WarningController : ControllerBase
    {
        private readonly IWarningService _warningService;

        public WarningController(IWarningService warningService)
        {
            _warningService = warningService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateWarningDto dto)
        {
            await _warningService.AddWarning(dto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateWarningDto dto)
        {
            await _warningService.UpdateWarning(dto);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            await _warningService.DeleteWarning(id);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetById(long id)
        {
            return Ok(await _warningService.GetById(id));
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll(GetWarningsDto dto)
        {
            return Ok(await _warningService.WarningsList(dto));
        }
    }
}
