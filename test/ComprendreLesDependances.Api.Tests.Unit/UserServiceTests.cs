using ComprendreLesDependances.Api.Models;
using ComprendreLesDependances.Api.Repositories;
using ComprendreLesDependances.Api.Services;
using FluentAssertions;
using NSubstitute;

namespace ComprendreLesDependances.Api.Tests.Unit;
public class UserServiceTests
{
    private readonly UserService _sut;
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();

    public UserServiceTests()
    {
        _sut = new UserService(_userRepository);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoUsersExist()
    {
        //Arrange
        _userRepository.GetAllAsync().Returns(Array.Empty<User>());

        //Act
        var users = await _sut.GetAllAsync();

        //Assert
        users.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAList_WhenUsersExist()
    {
        //Arrange
        var expectedUsers = new List<User>()
        {
            new User()
            {
                FullName = "Test",
                Id = Guid.NewGuid()
            },
            new User()
            {
                FullName = "Test2",
                Id = Guid.NewGuid()
            },
        };

        _userRepository.GetAllAsync().Returns(expectedUsers);

        //Act
        var users = await _sut.GetAllAsync();

        //Assert
        users.Should().NotBeEmpty();
        users.Should().HaveCount(2);
        users.Should().BeEquivalentTo(expectedUsers);
    }
}
