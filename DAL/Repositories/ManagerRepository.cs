using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly ClickAssignDbContext _context;

        public ManagerRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<Manager?> GetByIdAsync(int id)
        {
            return await _context.Managers.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Manager>> GetAllAsync()
        {
            return await _context.Managers.ToListAsync();
        }

        public async Task<Manager> AddAsync(Manager manager)
        {
            await _context.Managers.AddAsync(manager);
            await _context.SaveChangesAsync();
            return manager;
        }

        public async Task UpdateAsync(Manager manager)
        {
            _context.Managers.Update(manager);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var manager = await _context.Managers.FindAsync(id);
            if (manager == null)
                return false;

            _context.Managers.Remove(manager);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Manager?> GetByUsernameAsync(string username)
        {
            return await _context.Managers.FirstOrDefaultAsync(m => m.Username == username);
        }
    }
}