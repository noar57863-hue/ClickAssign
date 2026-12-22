using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly ClickAssignDbContext _context;

        public SchoolRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<School?> GetByIdAsync(int id)
        {
            return await _context.Schools
                .Include(s => s.SchoolType)
                .Include(s => s.Manager)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<School>> GetAllAsync()
        {
            return await _context.Schools
                .Include(s => s.SchoolType)
                .Include(s => s.Manager)
                .ToListAsync();
        }

        public async Task<List<School>> GetByManagerIdAsync(int managerId)
        {
            return await _context.Schools
                .Where(s => s.ManagerId == managerId)
                .Include(s => s.SchoolType)
                .Include(s => s.Manager)
                .ToListAsync();
        }

        public async Task<School?> GetByManagerAndNameAsync(int managerId, string name)
        {
            return await _context.Schools
                .FirstOrDefaultAsync(s => s.ManagerId == managerId && s.Name == name);
        }

        public async Task<School> AddAsync(School school)
        {
            await _context.Schools.AddAsync(school);
            await _context.SaveChangesAsync();
            return (await GetByIdAsync(school.Id))!;
        }

        public async Task UpdateAsync(School school)
        {
            _context.Schools.Update(school);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null)
                return false;

            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}