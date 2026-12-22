using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class TeacherSchoolTypeRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly TeacherSchoolTypeRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public TeacherSchoolTypeRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new TeacherSchoolTypeRepository(_context);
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
    public async Task GetByTeacherIdAsync_ReturnsOnlyTeacherItems()
    {
        var sara = TestData.Teacher("sara");
        var dina = TestData.Teacher("dina");
        var type = TestData.SchoolType();
        await SaveAsync(
            new TeacherSchoolType { Teacher = sara, SchoolType = type },
            new TeacherSchoolType { Teacher = dina, SchoolType = type });

        var result = await _repo.GetByTeacherIdAsync(sara.Id);

        Assert.Equal(sara.Id, Assert.Single(result).TeacherId);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenItemDoesNotExist()
    {
        Assert.False(await _repo.DeleteAsync(1, 1));
    }
}
