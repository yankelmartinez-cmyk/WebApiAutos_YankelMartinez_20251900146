using Microsoft.AspNetCore.Mvc;
using WebApiAutos_YankelMartinez_20251900146.Commons.Models;
using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutosController : ControllerBase
    {
        private readonly IAutosAppService _appService;

        public AutosController(IAutosAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var autos = await _appService.GetAllAsync();
            return Ok(new ApiResponse { Success = true, Data = autos });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var auto = await _appService.GetByIdAsync(id);
            if (auto == null)
                return NotFound(new ApiResponse { Success = false, Message = "Auto no encontrado." });
            return Ok(new ApiResponse { Success = true, Data = auto });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Auto auto)
        {
            await _appService.AddAsync(auto);
            return Ok(new ApiResponse { Success = true, Message = "Auto agregado correctamente." });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Auto auto)
        {
            await _appService.UpdateAsync(auto);
            return Ok(new ApiResponse { Success = true, Message = "Auto actualizado correctamente." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _appService.DeleteAsync(id);
            return Ok(new ApiResponse { Success = true, Message = "Auto eliminado correctamente." });
        }
    }
}