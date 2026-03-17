using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.DomainServices;
using WebApiAutos_YankelMartinez_20251900146.Features.Autos.Interfaces;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Features.Autos.AppServices
{
    public class CategoriasAppService : ICategoriasAppService
    {
        private readonly ICategoriasRepository _repository;
        private readonly AutosDomainService _domainService;

        public CategoriasAppService(ICategoriasRepository repository, AutosDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AddAsync(Categoria categoria)
        {
            _domainService.ValidarCategoria(categoria.Nombre);
            await _repository.AddAsync(categoria);
        }
    }
}