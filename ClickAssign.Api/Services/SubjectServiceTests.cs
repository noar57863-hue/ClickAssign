using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class SubjectServiceTests
{
    private readonly Mock<ISubjectRepository> _repo = new();
    private readonly SubjectService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public SubjectServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SubjectProfile>();
        });

        _service = new SubjectService(_repo.Object, config.CreateMapper());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_Throws_WhenNameIsMissing(string name)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(new SubjectPostDto { Name = name }));

        _repo.Verify(r => r.AddAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenNameAlreadyExists()
    {
        _repo.Setup(r => r.GetByNameAsync("מתמטיקה")).ReturnsAsync(new Subject());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(new SubjectPostDto { Name = "מתמטיקה" }));
    }
}
