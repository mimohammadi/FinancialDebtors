using Application.Dtos.Debtors;
using Application.Dtos.Warnings;
using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DebtorController : ControllerBase
    {
        private readonly IDebtorService _debtorService;

        public DebtorController(IDebtorService debtorService)
        {
            _debtorService = debtorService;
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll(GetDebtorsDto dto)
        {
            return Ok(await _debtorService.DebtorsList(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(List<UpsertDebtorDto> dto)
        {
            await _debtorService.UpsertDebtors(dto);
            return Ok();
        }
    }
}
