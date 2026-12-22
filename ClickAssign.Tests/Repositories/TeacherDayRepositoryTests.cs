using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class TeacherDayRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly TeacherDayRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public TeacherDayRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new TeacherDayRepository(_context);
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

    private static TeacherDay Day(Teacher teacher, DayOfWeek day) => new()
    {
        Teacher = teacher,
        DayOfWeek = day,
        StartTime = new TimeOnly(8, 0),
        EndTime = new TimeOnly(13, 0)
    };

    [Fact]
    public async Task GetByTeacherIdAsync_ReturnsOnlyTeacherDays()
    {
        var sara = TestData.Teacher("sara");
        var dina = TestData.Teacher("dina");
        await SaveAsync(Day(sara, DayOfWeek.Sunday), Day(sara, DayOfWeek.Monday), Day(dina, DayOfWeek.Sunday));

        var result = await _repo.GetByTeacherIdAsync(sara.Id);

        Assert.Equal(2, result.Count);
        Assert.All(result, d => Assert.Equal(sara.Id, d.TeacherId));
    }

    [Fact]
    public async Task AddAsync_Throws_WhenTeacherAlreadyHasThatDay()
    {
        var teacher = TestData.Teacher();
        await SaveAsync(Day(teacher, DayOfWeek.Sunday));
        var duplicate = Day(teacher, DayOfWeek.Sunday);
        duplicate.Teacher = null;
        duplicate.TeacherId = teacher.Id;

        await Assert.ThrowsAsync<DbUpdateException>(() => _repo.AddAsync(duplicate));
    }
}
