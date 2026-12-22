using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class SchoolRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly SchoolRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public SchoolRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new SchoolRepository(_context);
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
    public async Task GetByManagerIdAsync_ReturnsOnlyManagerSchools()
    {
        var rachel = TestData.Manager("rachel");
        var leah = TestData.Manager("leah");
        var type = TestData.SchoolType();
        await SaveAsync(TestData.School(rachel, type, "א"), TestData.School(leah, type, "ב"));

        var result = await _repo.GetByManagerIdAsync(rachel.Id);

        var school = Assert.Single(result);
        Assert.Equal("א", school.Name);
        Assert.NotNull(school.Manager);
        Assert.NotNull(school.SchoolType);
    }

    [Fact]
    public async Task GetByManagerAndNameAsync_ReturnsNull_WhenNameBelongsToAnotherManager()
    {
        var rachel = TestData.Manager("rachel");
        var leah = TestData.Manager("leah");
        await SaveAsync(TestData.School(rachel, TestData.SchoolType(), "אור"), leah);

        Assert.Null(await _repo.GetByManagerAndNameAsync(leah.Id, "אור"));
    }
}
