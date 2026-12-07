using DTO;

namespace BLL.Services
{
    public interface IMatchService
    {
        Task<MatchDto?> GetByIdAsync(int id);
        Task<List<MatchDto>> GetAllAsync();
        Task<List<MatchDto>> GetByRequestIdAsync(int requestId);
        Task<List<MatchDto>> GetByTeacherIdAsync(int teacherId);
        Task<MatchDto> AddAsync(MatchPostDto dto);
        Task<MatchDto?> RespondAsync(int id, MatchRespondDto dto);
    }
}