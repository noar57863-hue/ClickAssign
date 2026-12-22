using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly UserRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public UserRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new UserRepository(_context);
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
    public async Task GetByEmailAsync_ReturnsMatchingUser()
    {
        await SaveAsync(TestData.Teacher("sara"), TestData.Manager("rachel"));

        var result = await _repo.GetByEmailAsync("rachel@test.com");

        Assert.IsType<Manager>(result);
    }

    [Fact]
    public async Task GetByUsernameAsync_ReturnsNull_WhenNoMatch()
    {
        await SaveAsync(TestData.Teacher("sara"));

        Assert.Null(await _repo.GetByUsernameAsync("dina"));
    }
}
