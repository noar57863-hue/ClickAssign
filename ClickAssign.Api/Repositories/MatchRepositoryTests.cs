using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class MatchRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly MatchRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public MatchRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new MatchRepository(_context);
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

    private static SubstitutionRequest NewRequest() => TestData.Request(
        TestData.School(TestData.Manager(), TestData.SchoolType()), TestData.Subject());

    [Fact]
    public async Task GetByRequestIdAsync_ReturnsMatchesOrderedByScoreDescending()
    {
        var request = NewRequest();
        await SaveAsync(
            new Match { SubstitutionRequest = request, Teacher = TestData.Teacher("a"), Score = 40 },
            new Match { SubstitutionRequest = request, Teacher = TestData.Teacher("b"), Score = 90 });

        var result = await _repo.GetByRequestIdAsync(request.Id);

        Assert.Equal(new[] { 90, 40 }, result.Select(m => m.Score));
        Assert.All(result, m => Assert.NotNull(m.Teacher));
    }

    [Fact]
    public async Task GetByRequestAndTeacherAsync_ReturnsNull_WhenTeacherHasNoMatch()
    {
        var request = NewRequest();
        var teacher = TestData.Teacher();
        await SaveAsync(new Match { SubstitutionRequest = request, Teacher = teacher });

        Assert.Null(await _repo.GetByRequestAndTeacherAsync(request.Id, teacher.Id + 100));
    }
}
