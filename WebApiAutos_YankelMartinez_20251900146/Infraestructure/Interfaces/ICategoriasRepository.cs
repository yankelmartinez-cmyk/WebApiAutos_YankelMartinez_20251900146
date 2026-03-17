using WebApiAutos_YankelMartinez_20251900146.Entities;

namespace WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces
{
    public interface ICategoriasRepository
    {
        Task<List<Categoria>> GetAllAsync();
        Task AddAsync(Categoria categoria);
    }
}