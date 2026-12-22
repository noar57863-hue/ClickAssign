using BLL.Services;
using ClickAssign.Api.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ClickAssign.Tests.Controllers;

public class TeacherSubjectsControllerTests
{
    private readonly Mock<ITeacherSubjectService> _service = new();
    private readonly TeacherSubjectsController _controller;

    // ה-Service מזויף: בודקים רק איזה קוד סטטוס הקונטרולר מחזיר
    public TeacherSubjectsControllerTests()
    {
        _controller = new TeacherSubjectsController(_service.Object);
    }

    [Fact]
    public async Task GetByKey_ReturnsNotFound_WhenNotFound()
    {
        _service.Setup(s => s.GetAsync(1, 2)).ReturnsAsync((TeacherSubjectDto?)null);

        var result = await _controller.GetByKey(1, 2);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Post_ReturnsCreated_WhenSucceeds()
    {
        var dto = new TeacherSubjectDto();
        _service.Setup(s => s.AddAsync(It.IsAny<TeacherSubjectPostDto>())).ReturnsAsync(dto);

        var result = await _controller.Post(new TeacherSubjectPostDto());

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal("GetByKey", createdResult.ActionName);
        Assert.Same(dto, createdResult.Value);
    }
}
