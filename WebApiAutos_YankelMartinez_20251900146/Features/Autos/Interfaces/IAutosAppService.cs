using WebApiAutos_YankelMartinez_20251900146.Entities;

namespace WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces
{
    public interface IAutosAppService
    {
        Task<List<Auto>> GetAllAsync();
        Task<Auto?> GetByIdAsync(int id);
        Task AddAsync(Auto auto);
        Task UpdateAsync(Auto auto);
        Task DeleteAsync(int id);
    }
}