using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TeacherSubjectRepository : ITeacherSubjectRepository
    {
        private readonly ClickAssignDbContext _context;

        public TeacherSubjectRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<TeacherSubject?> GetAsync(int teacherId, int subjectId)
        {
            return await _context.TeacherSubjects
                .Include(x => x.Teacher)
                .Include(x => x.Subject)
                .FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.SubjectId == subjectId);
        }

        public async Task<List<TeacherSubject>> GetAllAsync()
        {
            return await _context.TeacherSubjects
                .Include(x => x.Teacher)
                .Include(x => x.Subject)
                .ToListAsync();
        }

        public async Task<List<TeacherSubject>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherSubjects
                .Where(x => x.TeacherId == teacherId)
                .Include(x => x.Teacher)
                .Include(x => x.Subject)
                .ToListAsync();
        }

        public async Task<TeacherSubject> AddAsync(TeacherSubject item)
        {
            await _context.TeacherSubjects.AddAsync(item);
            await _context.SaveChangesAsync();
            return (await GetAsync(item.TeacherId, item.SubjectId))!;
        }

        public async Task<bool> DeleteAsync(int teacherId, int subjectId)
        {
            var item = await _context.TeacherSubjects.FindAsync(teacherId, subjectId);
            if (item == null)
                return false;

            _context.TeacherSubjects.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}