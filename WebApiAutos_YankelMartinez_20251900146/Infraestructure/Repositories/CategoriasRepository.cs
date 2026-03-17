using Microsoft.EntityFrameworkCore;
using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Databases;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Infrastructure.Repositories
{
    public class CategoriasRepository : ICategoriasRepository
    {
        private readonly AutosDbContext _context;

        public CategoriasRepository(AutosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task AddAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
        }
    }
}