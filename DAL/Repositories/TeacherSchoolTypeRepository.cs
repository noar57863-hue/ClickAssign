using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TeacherSchoolTypeRepository : ITeacherSchoolTypeRepository
    {
        private readonly ClickAssignDbContext _context;

        public TeacherSchoolTypeRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<TeacherSchoolType?> GetAsync(int teacherId, int schoolTypeId)
        {
            return await _context.TeacherSchoolTypes
                .Include(x => x.Teacher)
                .Include(x => x.SchoolType)
                .FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.SchoolTypeId == schoolTypeId);
        }

        public async Task<List<TeacherSchoolType>> GetAllAsync()
        {
            return await _context.TeacherSchoolTypes
                .Include(x => x.Teacher)
                .Include(x => x.SchoolType)
                .ToListAsync();
        }

        public async Task<List<TeacherSchoolType>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherSchoolTypes
                .Where(x => x.TeacherId == teacherId)
                .Include(x => x.Teacher)
                .Include(x => x.SchoolType)
                .ToListAsync();
        }

        public async Task<TeacherSchoolType> AddAsync(TeacherSchoolType item)
        {
            await _context.TeacherSchoolTypes.AddAsync(item);
            await _context.SaveChangesAsync();
            return (await GetAsync(item.TeacherId, item.SchoolTypeId))!;
        }

        public async Task<bool> DeleteAsync(int teacherId, int schoolTypeId)
        {
            var item = await _context.TeacherSchoolTypes.FindAsync(teacherId, schoolTypeId);
            if (item == null)
                return false;

            _context.TeacherSchoolTypes.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}