using DTO;

namespace BLL.Services
{
    public interface ISubjectService
    {
        Task<SubjectDto?> GetByIdAsync(int id);
        Task<List<SubjectDto>> GetAllAsync();
        Task<SubjectDto> AddAsync(SubjectPostDto dto);
    }
}