using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MatchRepository : IMatchRepository
    {
        private readonly ClickAssignDbContext _context;

        public MatchRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<Match?> GetByIdAsync(int id)
        {
            return await _context.Matches
                .Include(m => m.Teacher)
                .Include(m => m.SubstitutionRequest)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Match>> GetAllAsync()
        {
            return await _context.Matches
                .Include(m => m.Teacher)
                .Include(m => m.SubstitutionRequest)
                .ToListAsync();
        }

        public async Task<List<Match>> GetByRequestIdAsync(int requestId)
        {
            return await _context.Matches
                .Where(m => m.SubstitutionRequestId == requestId)
                .Include(m => m.Teacher)
                .OrderByDescending(m => m.Score)
                .ToListAsync();
        }

        public async Task<List<Match>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.Matches
                .Where(m => m.TeacherId == teacherId)
                .Include(m => m.Teacher)
                .Include(m => m.SubstitutionRequest)
                .ToListAsync();
        }

        public async Task<Match?> GetByRequestAndTeacherAsync(int requestId, int teacherId)
        {
            return await _context.Matches
                .FirstOrDefaultAsync(m => m.SubstitutionRequestId == requestId && m.TeacherId == teacherId);
        }

        public async Task<Match> AddAsync(Match match)
        {
            await _context.Matches.AddAsync(match);
            await _context.SaveChangesAsync();
            return (await GetByIdAsync(match.Id))!;
        }

        public async Task UpdateAsync(Match match)
        {
            _context.Entry(match).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null)
                return false;

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}