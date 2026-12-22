using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SchoolTypeRepository : ISchoolTypeRepository
    {
        private readonly ClickAssignDbContext _context;

        public SchoolTypeRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<SchoolType?> GetByIdAsync(int id)
        {
            return await _context.SchoolTypes.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<SchoolType>> GetAllAsync()
        {
            return await _context.SchoolTypes.OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<SchoolType?> GetByNameAsync(string name)
        {
            return await _context.SchoolTypes.FirstOrDefaultAsync(s => s.Name == name);
        }

        public async Task<SchoolType> AddAsync(SchoolType schoolType)
        {
            await _context.SchoolTypes.AddAsync(schoolType);
            await _context.SaveChangesAsync();
            return schoolType;
        }

        public async Task UpdateAsync(SchoolType schoolType)
        {
            _context.SchoolTypes.Update(schoolType);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var schoolType = await _context.SchoolTypes.FindAsync(id);
            if (schoolType == null)
                return false;

            _context.SchoolTypes.Remove(schoolType);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
