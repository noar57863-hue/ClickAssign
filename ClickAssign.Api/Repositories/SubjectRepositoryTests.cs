using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class SubjectRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly SubjectRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public SubjectRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new SubjectRepository(_context);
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
    public async Task GetByNameAsync_ReturnsMatchingSubject()
    {
        await SaveAsync(TestData.Subject("מתמטיקה"), TestData.Subject("אנגלית"));

        var result = await _repo.GetByNameAsync("אנגלית");

        Assert.NotNull(result);
        Assert.Equal("אנגלית", result.Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsSubjectsOrderedByName()
    {
        await SaveAsync(TestData.Subject("מתמטיקה"), TestData.Subject("אנגלית"));

        var result = await _repo.GetAllAsync();

        Assert.Equal(new[] { "אנגלית", "מתמטיקה" }, result.Select(s => s.Name));
    }
}
