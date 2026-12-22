using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class TeacherSubjectRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly TeacherSubjectRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public TeacherSubjectRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new TeacherSubjectRepository(_context);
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
    public async Task GetByTeacherIdAsync_ReturnsOnlyTeacherSubjects()
    {
        var sara = TestData.Teacher("sara");
        var dina = TestData.Teacher("dina");
        var math = TestData.Subject("מתמטיקה");
        var english = TestData.Subject("אנגלית");
        await SaveAsync(
            new TeacherSubject { Teacher = sara, Subject = math },
            new TeacherSubject { Teacher = dina, Subject = english });

        var result = await _repo.GetByTeacherIdAsync(sara.Id);

        Assert.Equal("מתמטיקה", Assert.Single(result).Subject!.Name);
    }

    [Fact]
    public async Task DeleteAsync_RemovesItem()
    {
        var item = new TeacherSubject { Teacher = TestData.Teacher(), Subject = TestData.Subject() };
        await SaveAsync(item);

        var deleted = await _repo.DeleteAsync(item.TeacherId, item.SubjectId);

        Assert.True(deleted);
        Assert.Empty(await _repo.GetAllAsync());
    }
}
