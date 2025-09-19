using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using TaskMan.Server.Controllers;
using TaskMan.Shared.Interfaces;

namespace TaskMan.Server.Tests;

public class ControllerTests
{
    private readonly ITaskRepository _repo;
    private readonly TaskController _controller;

    public ControllerTests()
    {
        _repo = Substitute.For<ITaskRepository>();
        _controller = new TaskController(_repo);
    }

    [Fact]
    public async Task GetTaskById_ShouldReturnNotFound_WhenMissing()
    {
        // Arrange
        _repo.GetById(1).Returns((Shared.Models.Task?)null);

        // Act
        var result = await _controller.GetTaskById(1);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}