using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SubstitutionRequestRepository : ISubstitutionRequestRepository
    {
        private readonly ClickAssignDbContext _context;

        public SubstitutionRequestRepository(ClickAssignDbContext context)
        {
            _context = context;
        }

        public async Task<SubstitutionRequest?> GetByIdAsync(int id)
        {
            return await _context.SubstitutionRequests
                .Include(r => r.School)
                .Include(r => r.Subject)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<SubstitutionRequest>> GetAllAsync()
        {
            return await _context.SubstitutionRequests
                .Include(r => r.School)
                .Include(r => r.Subject)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<SubstitutionRequest>> GetBySchoolIdAsync(int schoolId)
        {
            return await _context.SubstitutionRequests
                .Where(r => r.SchoolId == schoolId)
                .Include(r => r.School)
                .Include(r => r.Subject)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<SubstitutionRequest>> GetByManagerIdAsync(int managerId)
        {
            return await _context.SubstitutionRequests
                .Where(r => r.School!.ManagerId == managerId)
                .Include(r => r.School)
                .Include(r => r.Subject)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<SubstitutionRequest> AddAsync(SubstitutionRequest request)
        {
            await _context.SubstitutionRequests.AddAsync(request);
            await _context.SaveChangesAsync();
            return (await GetByIdAsync(request.Id))!;
        }

        public async Task UpdateAsync(SubstitutionRequest request)
        {
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.SubstitutionRequests.FindAsync(id);
            if (request == null)
                return false;

            _context.SubstitutionRequests.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}