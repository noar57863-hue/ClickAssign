using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class ManagerRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly ManagerRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public ManagerRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new ManagerRepository(_context);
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
    public async Task GetByUsernameAsync_ReturnsMatchingManager()
    {
        await SaveAsync(TestData.Manager("rachel"), TestData.Manager("leah"));

        var result = await _repo.GetByUsernameAsync("leah");

        Assert.NotNull(result);
        Assert.Equal("leah", result.Username);
    }

    [Fact]
    public async Task GetByUsernameAsync_ReturnsNull_WhenNoMatch()
    {
        await SaveAsync(TestData.Manager("rachel"));

        Assert.Null(await _repo.GetByUsernameAsync("dina"));
    }

    [Fact]
    public async Task DeleteAsync_RemovesManager()
    {
        var manager = TestData.Manager();
        await SaveAsync(manager);

        var deleted = await _repo.DeleteAsync(manager.Id);

        Assert.True(deleted);
        Assert.Empty(await _repo.GetAllAsync());
    }
}
