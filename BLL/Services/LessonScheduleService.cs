using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class LessonScheduleService : ILessonScheduleService
    {
        private readonly ILessonScheduleRepository _repository;
        private readonly ISubstitutionRequestRepository _requestRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IMapper _mapper;

        public LessonScheduleService(
            ILessonScheduleRepository repository,
            ISubstitutionRequestRepository requestRepository,
            ITeacherRepository teacherRepository,
            IMapper mapper)
        {
            _repository = repository;
            _requestRepository = requestRepository;
            _teacherRepository = teacherRepository;
            _mapper = mapper;
        }

        public async Task<LessonScheduleDto?> GetByIdAsync(int id)
        {
            var lesson = await _repository.GetByIdAsync(id);
            return _mapper.Map<LessonScheduleDto?>(lesson);
        }

        public async Task<List<LessonScheduleDto>> GetAllAsync()
        {
            var lessons = await _repository.GetAllAsync();
            return _mapper.Map<List<LessonScheduleDto>>(lessons);
        }

        public async Task<List<LessonScheduleDto>> GetByRequestIdAsync(int requestId)
        {
            var lessons = await _repository.GetByRequestIdAsync(requestId);
            return _mapper.Map<List<LessonScheduleDto>>(lessons);
        }

        public async Task<LessonScheduleDto> AddAsync(LessonSchedulePostDto dto)
        {
            var request = await _requestRepository.GetByIdAsync(dto.SubstitutionRequestId);
            if (request == null)
                throw new ArgumentException("הבקשה שנבחרה לא קיימת");

            if (string.IsNullOrWhiteSpace(dto.Grade))
                throw new ArgumentException("חובה להזין כיתה");

            if (dto.EndTime <= dto.StartTime)
                throw new ArgumentException("שעת הסיום חייבת להיות אחרי שעת ההתחלה");

            if (dto.Date < request.StartDate || dto.Date > request.EndDate)
                throw new ArgumentException("תאריך השיעור חייב להיות בתוך תקופת הבקשה");

            dto.Grade = dto.Grade.Trim();

            var lesson = _mapper.Map<LessonSchedule>(dto);
            var added = await _repository.AddAsync(lesson);
            return _mapper.Map<LessonScheduleDto>(added);
        }

        public async Task<LessonScheduleDto?> CompleteAsync(int id, LessonScheduleCompleteDto dto)
        {
            var lesson = await _repository.GetByIdAsync(id);
            if (lesson == null)
                return null;

            if (await _teacherRepository.GetByIdAsync(dto.ActualTeacherId) == null)
                throw new ArgumentException("המורה שנבחרה לא קיימת");

            if (dto.SatisfactionRating.HasValue
                && (dto.SatisfactionRating < 1 || dto.SatisfactionRating > 5))
            {
                throw new ArgumentException("הדירוג חייב להיות בין 1 ל-5");
            }

            lesson.ActualTeacherId = dto.ActualTeacherId;
            lesson.SatisfactionRating = dto.SatisfactionRating;

            await _repository.UpdateAsync(lesson);

            var updated = await _repository.GetByIdAsync(id);
            return _mapper.Map<LessonScheduleDto>(updated);
        }
    }
}