using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ClickAssignDbContext _context;

        public SubjectRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects.OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<Subject?> GetByNameAsync(string name)
        {
            return await _context.Subjects.FirstOrDefaultAsync(s => s.Name == name);
        }

        public async Task<Subject> AddAsync(Subject subject)
        {
            await _context.Subjects.AddAsync(subject);
            await _context.SaveChangesAsync();
            return subject;
        }

        public async Task UpdateAsync(Subject subject)
        {
            _context.Subjects.Update(subject);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
                return false;

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}