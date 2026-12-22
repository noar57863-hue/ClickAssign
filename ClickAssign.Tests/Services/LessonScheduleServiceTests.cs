using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class LessonScheduleServiceTests
{
    private readonly Mock<ILessonScheduleRepository> _repo = new();
    private readonly Mock<ISubstitutionRequestRepository> _requests = new();
    private readonly Mock<ITeacherRepository> _teachers = new();
    private readonly LessonScheduleService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public LessonScheduleServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<LessonScheduleProfile>();
        });

        _service = new LessonScheduleService(_repo.Object, _requests.Object, _teachers.Object, config.CreateMapper());
    }

    private static SubstitutionRequest Request() => new()
    {
        Id = 1,
        StartDate = new DateOnly(2027, 1, 1),
        EndDate = new DateOnly(2027, 1, 31)
    };

    private static LessonSchedulePostDto ValidDto() => new()
    {
        SubstitutionRequestId = 1,
        Date = new DateOnly(2027, 1, 10),
        StartTime = new TimeOnly(9, 0),
        EndTime = new TimeOnly(10, 0),
        Grade = " ט "
    };

    [Fact]
    public async Task AddAsync_TrimsGradeAndSaves_WhenValid()
    {
        _requests.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Request());
        _repo.Setup(r => r.AddAsync(It.IsAny<LessonSchedule>())).ReturnsAsync((LessonSchedule l) => l);

        var result = await _service.AddAsync(ValidDto());

        Assert.Equal("ט", result.Grade);
        _repo.Verify(r => r.AddAsync(It.IsAny<LessonSchedule>()), Times.Once);
    }

    [Theory]
    [InlineData(1)]   // תחילת התקופה
    [InlineData(31)]  // סוף התקופה
    public async Task AddAsync_AcceptsDateOnPeriodBoundary(int day)
    {
        _requests.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Request());
        _repo.Setup(r => r.AddAsync(It.IsAny<LessonSchedule>())).ReturnsAsync((LessonSchedule l) => l);
        var dto = ValidDto();
        dto.Date = new DateOnly(2027, 1, day);

        var result = await _service.AddAsync(dto);

        Assert.Equal(dto.Date, result.Date);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenDateIsOutsidePeriod()
    {
        _requests.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Request());
        var dto = ValidDto();
        dto.Date = new DateOnly(2027, 2, 1);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync(dto));

        _repo.Verify(r => r.AddAsync(It.IsAny<LessonSchedule>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenEndTimeEqualsStartTime()
    {
        _requests.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Request());
        var dto = ValidDto();
        dto.EndTime = dto.StartTime;

        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync(dto));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task CompleteAsync_Throws_WhenRatingIsOutOfRange(int rating)
    {
        _repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new LessonSchedule { Id = 5 });
        _teachers.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Teacher { Id = 3 });
        var dto = new LessonScheduleCompleteDto { ActualTeacherId = 3, SatisfactionRating = rating };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CompleteAsync(5, dto));

        _repo.Verify(r => r.UpdateAsync(It.IsAny<LessonSchedule>()), Times.Never);
    }
}
