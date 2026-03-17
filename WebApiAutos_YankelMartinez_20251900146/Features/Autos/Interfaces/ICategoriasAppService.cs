using WebApiAutos_YankelMartinez_20251900146.Entities;

namespace WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces
{
    public interface ICategoriasAppService
    {
        Task<List<Categoria>> GetAllAsync();
        Task AddAsync(Categoria categoria);
    }
}