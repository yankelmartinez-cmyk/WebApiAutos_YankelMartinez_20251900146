using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.DomainServices;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Features.Autos.AppServices
{
    public class AutosAppService : IAutosAppService
    {
        private readonly IAutosRepository _repository;
        private readonly AutosDomainService _domainService;

        public AutosAppService(IAutosRepository repository, AutosDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<List<Auto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Auto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(Auto auto)
        {
            _domainService.ValidarAuto(auto.Nombre, auto.Descripcion, auto.CategoriaId);
            await _repository.AddAsync(auto);
        }

        public async Task UpdateAsync(Auto auto)
        {
            _domainService.ValidarAuto(auto.Nombre, auto.Descripcion, auto.CategoriaId);
            await _repository.UpdateAsync(auto);
        }

        public async Task DeleteAsync(int id)
        {
            var auto = await _repository.GetByIdAsync(id);
            if (auto == null)
                throw new Exception("Auto no encontrado.");
            await _repository.DeleteAsync(auto);
        }
    }
}