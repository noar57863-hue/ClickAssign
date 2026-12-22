using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class SubstitutionRequestService : ISubstitutionRequestService
    {
        private readonly ISubstitutionRequestRepository _repository;
        private readonly ISchoolRepository _schoolRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;

        public SubstitutionRequestService(
            ISubstitutionRequestRepository repository,
            ISchoolRepository schoolRepository,
            ISubjectRepository subjectRepository,
            IMapper mapper)
        {
            _repository = repository;
            _schoolRepository = schoolRepository;
            _subjectRepository = subjectRepository;
            _mapper = mapper;
        }

        public async Task<SubstitutionRequestDto?> GetByIdAsync(int id)
        {
            var request = await _repository.GetByIdAsync(id);
            return _mapper.Map<SubstitutionRequestDto?>(request);
        }

        public async Task<List<SubstitutionRequestDto>> GetAllAsync()
        {
            var requests = await _repository.GetAllAsync();
            return _mapper.Map<List<SubstitutionRequestDto>>(requests);
        }

        public async Task<List<SubstitutionRequestDto>> GetBySchoolIdAsync(int schoolId)
        {
            var requests = await _repository.GetBySchoolIdAsync(schoolId);
            return _mapper.Map<List<SubstitutionRequestDto>>(requests);
        }

        public async Task<List<SubstitutionRequestDto>> GetByManagerIdAsync(int managerId)
        {
            var requests = await _repository.GetByManagerIdAsync(managerId);
            return _mapper.Map<List<SubstitutionRequestDto>>(requests);
        }

        public async Task<SubstitutionRequestDto> AddAsync(SubstitutionRequestPostDto dto)
        {
            if (await _schoolRepository.GetByIdAsync(dto.SchoolId) == null)
                throw new ArgumentException("המוסד שנבחר לא קיים");

            await ValidateDetailsAsync(dto.SubjectId, dto.StartDate, dto.EndDate,
                dto.MinSeniorityYears, dto.OfferedHourlyRate);

            var request = _mapper.Map<SubstitutionRequest>(dto);
            request.RequirementsDescription = dto.RequirementsDescription?.Trim() ?? string.Empty;

            var added = await _repository.AddAsync(request);
            return _mapper.Map<SubstitutionRequestDto>(added);
        }

        public async Task<SubstitutionRequestDto?> UpdateAsync(int id, SubstitutionRequestUpdateDto dto)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request == null)
                return null;

            await ValidateDetailsAsync(dto.SubjectId, dto.StartDate, dto.EndDate,
                dto.MinSeniorityYears, dto.OfferedHourlyRate);

            request.SubjectId = dto.SubjectId;
            request.StartDate = dto.StartDate;
            request.EndDate = dto.EndDate;
            request.MinSeniorityYears = dto.MinSeniorityYears;
            request.OfferedHourlyRate = dto.OfferedHourlyRate;
            request.RequirementsDescription = dto.RequirementsDescription?.Trim() ?? string.Empty;
            request.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(request);

            var updated = await _repository.GetByIdAsync(id);
            return _mapper.Map<SubstitutionRequestDto>(updated);
        }

        public async Task<SubstitutionRequestDto?> UpdateStatusAsync(int id, SubstitutionRequestStatusDto dto)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request == null)
                return null;

            if (!Enum.TryParse<RequestStatus>(dto.Status, true, out var status)
                || !Enum.IsDefined(typeof(RequestStatus), status))
            {
                throw new ArgumentException(
                    "הסטטוס חייב להיות אחד מאלה: Pending, TeachersFound, Assigned, Completed");
            }

            request.Status = status;
            request.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(request);
            return _mapper.Map<SubstitutionRequestDto>(request);
        }

        private async Task ValidateDetailsAsync(
            int subjectId, DateOnly startDate, DateOnly endDate,
            int minSeniorityYears, decimal hourlyRate)
        {
            if (await _subjectRepository.GetByIdAsync(subjectId) == null)
                throw new ArgumentException("המקצוע שנבחר לא קיים");

            if (endDate < startDate)
                throw new ArgumentException("תאריך הסיום לא יכול להיות לפני תאריך ההתחלה");

            if (minSeniorityYears < 0)
                throw new ArgumentException("הוותק המינימלי לא יכול להיות שלילי");

            if (hourlyRate <= 0)
                throw new ArgumentException("השכר השעתי חייב להיות גדול מאפס");
        }
    }
}