using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class TeacherRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly TeacherRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public TeacherRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new TeacherRepository(_context);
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

    [Fact]
    public async Task GetLookingForWorkAsync_ReturnsOnlyTeachersLookingForWork()
    {
        var looking = TestData.Teacher("sara");
        var busy = TestData.Teacher("dina");
        busy.IsLookingForWork = false;
        await SaveAsync(looking, busy);

        var result = await _repo.GetLookingForWorkAsync();

        Assert.Equal("sara", Assert.Single(result).Username);
    }

    [Fact]
    public async Task GetLookingForWorkAsync_ReturnsEmpty_WhenNoOneIsLooking()
    {
        var busy = TestData.Teacher();
        busy.IsLookingForWork = false;
        await SaveAsync(busy);

        Assert.Empty(await _repo.GetLookingForWorkAsync());
    }
}
