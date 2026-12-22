using DTO;

namespace BLL.Services
{
    public interface ISubstitutionRequestService
    {
        Task<SubstitutionRequestDto?> GetByIdAsync(int id);
        Task<List<SubstitutionRequestDto>> GetAllAsync();
        Task<List<SubstitutionRequestDto>> GetBySchoolIdAsync(int schoolId);
        Task<List<SubstitutionRequestDto>> GetByManagerIdAsync(int managerId);
        Task<SubstitutionRequestDto> AddAsync(SubstitutionRequestPostDto dto);
        Task<SubstitutionRequestDto?> UpdateAsync(int id, SubstitutionRequestUpdateDto dto);
        Task<SubstitutionRequestDto?> UpdateStatusAsync(int id, SubstitutionRequestStatusDto dto);
    }
}