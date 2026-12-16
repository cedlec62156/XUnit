using Bogus;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using User.Api.Tests.Unit.Services.Fakers;
using Users.Api.Contracts;
using Users.Api.Controllers;
using UserModel = Users.Api.Models.User;
using Users.Api.Services;

namespace User.Api.Tests.Unit.Controllers;

public class UserControllerTests
{
    private readonly IUserService _userService = Substitute.For<IUserService>();
    private readonly UserController _sut;

    public UserControllerTests()
    {
        _sut = new UserController(_userService);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOkWithMappedUsers()
    {
        var users = new UserFake().Generate(3);
        _userService.GetAllAsync().Returns(users);

        var result = await _sut.GetAll();

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(users.Select(user => new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName
        }));
        await _userService.Received(1).GetAllAsync();
    }

    [Fact]
    public async Task GetById_ShouldReturnOkWithMappedUser_WhenUserExists()
    {
        var user = new UserFake().Generate();
        _userService.GetByIdAsync(user.Id).Returns(user);

        var result = await _sut.GetById(user.Id);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(new UserResponse { Id = user.Id, FullName = user.FullName });
        await _userService.Received(1).GetByIdAsync(user.Id);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        var userId = Guid.NewGuid();
        _userService.GetByIdAsync(userId).Returns(Task.FromResult<UserModel?>(null));

        var result = await _sut.GetById(userId);

        result.Should().BeOfType<NotFoundResult>();
        await _userService.Received(1).GetByIdAsync(userId);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedAtActionWithUser_WhenServiceCreatesUser()
    {
        var request = new CreateUserRequest { FullName = new Faker().Name.FullName() };
        _userService.CreateAsync(Arg.Any<UserModel>()).Returns(true);

        var result = await _sut.Create(request);

        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(UserController.GetById));
        var response = createdResult.Value.Should().BeOfType<UserResponse>().Subject;
        response.Id.Should().NotBeEmpty();
        response.FullName.Should().Be(request.FullName);
        createdResult.RouteValues.Should().ContainKey("id");
        createdResult.RouteValues!["id"].Should().Be(response.Id);
        await _userService.Received(1).CreateAsync(Arg.Is<UserModel>(user =>
            user.FullName == request.FullName && user.Id != Guid.Empty));
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenServiceDoesNotCreateUser()
    {
        var request = new CreateUserRequest { FullName = new Faker().Name.FullName() };
        _userService.CreateAsync(Arg.Any<UserModel>()).Returns(false);

        var result = await _sut.Create(request);

        result.Should().BeOfType<BadRequestResult>();
        await _userService.Received(1).CreateAsync(Arg.Is<UserModel>(user => user.FullName == request.FullName));
    }

    [Fact]
    public async Task DeleteById_ShouldReturnOk_WhenUserIsDeleted()
    {
        var userId = Guid.NewGuid();
        _userService.DeleteByIdAsync(userId).Returns(true);

        var result = await _sut.DeleteById(userId);

        result.Should().BeOfType<OkResult>();
        await _userService.Received(1).DeleteByIdAsync(userId);
    }

    [Fact]
    public async Task DeleteById_ShouldReturnNotFound_WhenUserIsNotDeleted()
    {
        var userId = Guid.NewGuid();
        _userService.DeleteByIdAsync(userId).Returns(false);

        var result = await _sut.DeleteById(userId);

        result.Should().BeOfType<NotFoundResult>();
        await _userService.Received(1).DeleteByIdAsync(userId);
    }
}
