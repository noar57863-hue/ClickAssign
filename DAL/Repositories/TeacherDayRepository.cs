using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TeacherDayRepository : ITeacherDayRepository
    {
        private readonly ClickAssignDbContext _context;

        public TeacherDayRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<TeacherDay?> GetByIdAsync(int id)
        {
            return await _context.TeacherDays.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<TeacherDay>> GetAllAsync()
        {
            return await _context.TeacherDays.ToListAsync();
        }

        public async Task<TeacherDay> AddAsync(TeacherDay teacherDay)
        {
            await _context.TeacherDays.AddAsync(teacherDay);
            await _context.SaveChangesAsync();
            return teacherDay;
        }

        public async Task UpdateAsync(TeacherDay teacherDay)
        {
            _context.TeacherDays.Update(teacherDay);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var day = await _context.TeacherDays.FindAsync(id);
            if (day == null)
                return false;

            _context.TeacherDays.Remove(day);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TeacherDay>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherDays
                .Where(d => d.TeacherId == teacherId)
                .ToListAsync();
        }
    }
}