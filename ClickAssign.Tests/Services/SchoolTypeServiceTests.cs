using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;

namespace ClickAssign.Tests.Services;

public class SchoolTypeServiceTests
{
    private readonly Mock<ISchoolTypeRepository> _repo = new();
    private readonly SchoolTypeService _service;

    // ה-Repository מזויף (Mock), ה-AutoMapper אמיתי
    public SchoolTypeServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SchoolTypeProfile>();
        });

        _service = new SchoolTypeService(_repo.Object, config.CreateMapper());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_Throws_WhenNameIsMissing(string name)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(new SchoolTypePostDto { Name = name }));

        _repo.Verify(r => r.AddAsync(It.IsAny<SchoolType>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_Throws_WhenNameAlreadyExists()
    {
        _repo.Setup(r => r.GetByNameAsync("תיכון")).ReturnsAsync(new SchoolType());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(new SchoolTypePostDto { Name = "תיכון" }));
    }
}
