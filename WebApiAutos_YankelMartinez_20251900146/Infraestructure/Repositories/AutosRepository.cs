using Microsoft.EntityFrameworkCore;
using WebApiAutos_YankelMartinez_20251900146.Entities;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Databases;
using WebApiAutos_YankelMartinez_20251900146.Infrastructure.Interfaces;

namespace WebApiAutos_YankelMartinez_20251900146.Infrastructure.Repositories
{
    public class AutosRepository : IAutosRepository
    {
        private readonly AutosDbContext _context;

        public AutosRepository(AutosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Auto>> GetAllAsync()
        {
            return await _context.Autos.ToListAsync();
        }

        public async Task<Auto?> GetByIdAsync(int id)
        {
            return await _context.Autos.FindAsync(id);
        }

        public async Task AddAsync(Auto auto)
        {
            _context.Autos.Add(auto);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Auto auto)
        {
            _context.Autos.Update(auto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Auto auto)
        {
            _context.Autos.Remove(auto);
            await _context.SaveChangesAsync();
        }
    }
}