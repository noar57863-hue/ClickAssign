using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class TeacherSchoolTypesControllerTests
{
    private readonly Mock<ITeacherSchoolTypeService> _service = new();
    private readonly TeacherSchoolTypesController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public TeacherSchoolTypesControllerTests()
    {
        _controller = new TeacherSchoolTypesController(_service.Object);
    }

    [Fact]
    public async Task GetByKey_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetAsync(1, 2)).ReturnsAsync((TeacherSchoolTypeDto?)null);

        var result = await _controller.GetByKey(1, 2);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new TeacherSchoolTypeDto();
        _service.Setup(s => s.AddAsync(It.IsAny<TeacherSchoolTypePostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new TeacherSchoolTypePostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetByKey", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }
}
