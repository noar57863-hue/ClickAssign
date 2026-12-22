using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class LessonScheduleRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly LessonScheduleRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public LessonScheduleRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new LessonScheduleRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    // שומר במסד ומנקה את הזיכרון של EF, כדי שהשליפה תגיע באמת מהמסד
    private async Task SaveAsync(params object[] entities)
    {
        _context.AddRange(entities);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
    }

    private static LessonSchedule Lesson(SubstitutionRequest request, int day, int hour) => new()
    {
        SubstitutionRequest = request,
        Date = new DateOnly(2027, 1, day),
        StartTime = new TimeOnly(hour, 0),
        EndTime = new TimeOnly(hour + 1, 0),
        Grade = "ט"
    };

    private static SubstitutionRequest NewRequest() => TestData.Request(
        TestData.School(TestData.Manager(), TestData.SchoolType()), TestData.Subject());

    [Fact]
    public async Task GetByRequestIdAsync_ReturnsOnlyRequestLessons_OrderedByDateAndTime()
    {
        var request = NewRequest();
        var other = TestData.Request(request.School!, request.Subject!);
        await SaveAsync(Lesson(request, 5, 10), Lesson(request, 3, 12), Lesson(request, 3, 8), Lesson(other, 1, 8));

        var result = await _repo.GetByRequestIdAsync(request.Id);

        Assert.Equal(3, result.Count);
        Assert.Equal(new[] { 8, 12, 10 }, result.Select(l => l.StartTime.Hour));
    }

    [Fact]
    public async Task AddAsync_SavesLesson()
    {
        var request = NewRequest();
        await SaveAsync(request);
        var lesson = Lesson(request, 2, 9);
        lesson.SubstitutionRequest = null;
        lesson.SubstitutionRequestId = request.Id;

        var added = await _repo.AddAsync(lesson);

        Assert.True(added.Id > 0);
        Assert.Equal(1, await _context.LessonSchedules.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenLessonDoesNotExist()
    {
        Assert.False(await _repo.DeleteAsync(99));
    }
}
