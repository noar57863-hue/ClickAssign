using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class SchoolTypeRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly SchoolTypeRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public SchoolTypeRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new SchoolTypeRepository(_context);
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
    public async Task GetAllAsync_ReturnsTypesOrderedByName()
    {
        await SaveAsync(TestData.SchoolType("תיכון"), TestData.SchoolType("יסודי"));

        var result = await _repo.GetAllAsync();

        Assert.Equal(new[] { "יסודי", "תיכון" }, result.Select(s => s.Name));
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsNull_WhenNoMatch()
    {
        await SaveAsync(TestData.SchoolType("תיכון"));

        Assert.Null(await _repo.GetByNameAsync("גן"));
    }
}
