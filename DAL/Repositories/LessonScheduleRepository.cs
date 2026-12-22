using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LessonScheduleRepository : ILessonScheduleRepository
    {
        private readonly ClickAssignDbContext _context;

        public LessonScheduleRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<LessonSchedule?> GetByIdAsync(int id)
        {
            return await _context.LessonSchedules
                .Include(l => l.ActualTeacher)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<LessonSchedule>> GetAllAsync()
        {
            return await _context.LessonSchedules
                .Include(l => l.ActualTeacher)
                .OrderBy(l => l.Date)
                .ThenBy(l => l.StartTime)
                .ToListAsync();
        }

        public async Task<List<LessonSchedule>> GetByRequestIdAsync(int requestId)
        {
            return await _context.LessonSchedules
                .Where(l => l.SubstitutionRequestId == requestId)
                .Include(l => l.ActualTeacher)
                .OrderBy(l => l.Date)
                .ThenBy(l => l.StartTime)
                .ToListAsync();
        }

        public async Task<LessonSchedule> AddAsync(LessonSchedule lesson)
        {
            await _context.LessonSchedules.AddAsync(lesson);
            await _context.SaveChangesAsync();
            return (await GetByIdAsync(lesson.Id))!;
        }

        public async Task UpdateAsync(LessonSchedule lesson)
        {
            _context.Entry(lesson).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lesson = await _context.LessonSchedules.FindAsync(id);
            if (lesson == null)
                return false;

            _context.LessonSchedules.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}