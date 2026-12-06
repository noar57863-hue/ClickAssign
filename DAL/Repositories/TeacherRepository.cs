using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ClickAssignDbContext _context;

        public TeacherRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<Teacher?> GetByIdAsync(int id)
        {
            return await _context.Teachers
                .Include(t => t.TeacherDays)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.Teachers
                .Include(t => t.TeacherDays)
                .ToListAsync();
        }

        public async Task<Teacher> AddAsync(Teacher teacher)
        {
            await _context.Teachers.AddAsync(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task UpdateAsync(Teacher teacher)
        {
            _context.Teachers.Update(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return false;

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Teacher>> GetLookingForWorkAsync()
        {
            return await _context.Teachers
                .Where(t => t.IsLookingForWork)
                .Include(t => t.TeacherDays)
                .ToListAsync();
        }
    }
}