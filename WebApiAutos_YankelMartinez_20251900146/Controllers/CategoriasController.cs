using Microsoft.AspNetCore.Mvc;
using WebApiAutos_YankelMartinez_20251900146.Commons.Models;
using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriasAppService _appService;

        public CategoriasController(ICategoriasAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _appService.GetAllAsync();
            return Ok(new ApiResponse { Success = true, Data = categorias });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Categoria categoria)
        {
            await _appService.AddAsync(categoria);
            return Ok(new ApiResponse { Success = true, Message = "Categoría agregada correctamente." });
        }
    }
}