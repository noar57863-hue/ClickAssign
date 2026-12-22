using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClickAssign.Tests.Repositories;

public class SubstitutionRequestRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ClickAssignDbContext _context;
    private readonly SubstitutionRequestRepository _repo;

    // הבנאי רץ לפני כל בדיקה, ולכן כל בדיקה מקבלת מסד חדש ונקי בזיכרון
    public SubstitutionRequestRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ClickAssignDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ClickAssignDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new SubstitutionRequestRepository(_context);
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
    public async Task GetByManagerIdAsync_ReturnsOnlyRequestsOfManagerSchools()
    {
        var rachel = TestData.Manager("rachel");
        var leah = TestData.Manager("leah");
        var type = TestData.SchoolType();
        var subject = TestData.Subject();
        var mine = TestData.Request(TestData.School(rachel, type, "א"), subject);
        var other = TestData.Request(TestData.School(leah, type, "ב"), subject);
        await SaveAsync(mine, other);

        var result = await _repo.GetByManagerIdAsync(rachel.Id);

        Assert.Equal(mine.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task GetBySchoolIdAsync_ReturnsNewestFirst()
    {
        var school = TestData.School(TestData.Manager(), TestData.SchoolType());
        var subject = TestData.Subject();
        var older = TestData.Request(school, subject);
        older.CreatedAt = new DateTime(2026, 1, 1);
        var newer = TestData.Request(school, subject);
        newer.CreatedAt = new DateTime(2026, 6, 1);
        await SaveAsync(older, newer);

        var result = await _repo.GetBySchoolIdAsync(school.Id);

        Assert.Equal(new[] { newer.Id, older.Id }, result.Select(r => r.Id));
    }

    [Fact]
    public async Task UpdateAsync_SavesNewStatus()
    {
        var request = TestData.Request(
            TestData.School(TestData.Manager(), TestData.SchoolType()), TestData.Subject());
        await SaveAsync(request);
        var saved = (await _repo.GetByIdAsync(request.Id))!;
        saved.Status = RequestStatus.Assigned;

        await _repo.UpdateAsync(saved);
        _context.ChangeTracker.Clear();

        Assert.Equal(RequestStatus.Assigned, (await _repo.GetByIdAsync(request.Id))!.Status);
    }
}
