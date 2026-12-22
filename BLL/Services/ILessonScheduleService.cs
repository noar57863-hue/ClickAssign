using DTO;

namespace BLL.Services
{
    public interface ILessonScheduleService
    {
        Task<LessonScheduleDto?> GetByIdAsync(int id);
        Task<List<LessonScheduleDto>> GetAllAsync();
        Task<List<LessonScheduleDto>> GetByRequestIdAsync(int requestId);
        Task<LessonScheduleDto> AddAsync(LessonSchedulePostDto dto);
        Task<LessonScheduleDto?> CompleteAsync(int id, LessonScheduleCompleteDto dto);
    }
}