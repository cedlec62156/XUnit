using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Api.Repositories;
using Users.Api.Models;
using Users.Api.Services;
using Bogus;
using User.Api.Tests.Unit.Services.Fakers;

namespace User.Api.Tests.Unit.Services
{
    public class UserServiceTests
    {
        private readonly UserService _sut;
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly ILogger<UserService> _logger = Substitute.For<ILogger<UserService>>();

        public UserServiceTests()
        {
            _sut = new UserService(_userRepository, _logger);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoUserExist()
        {
            // Arrange
            _userRepository.GetAllAsync().Returns(Enumerable.Empty<Users.Api.Models.User>());
            // Act
            var result = await _sut.GetAllAsync();
            // Assert
            result.Should().BeEmpty();
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnUsers_WhenUsersExist()
        {
            // Arrange
            var john = new Users.Api.Models.User() { Id = Guid.NewGuid(), FullName = "John Doe" };
           
            var expectedUsers = new[] { john };
            _userRepository.GetAllAsync().Returns(expectedUsers);
            // Act
            var result = await _sut.GetAllAsync();
            // Assert
            result.Should().BeEquivalentTo(expectedUsers);
        }

        [Fact]
        public async Task GetAllAsync_ShouldRethrow_WhenRepositoryThrows()
        {
            var exception = new InvalidOperationException("Repository failure");
            _userRepository.GetAllAsync().Returns(Task.FromException<IEnumerable<Users.Api.Models.User>>(exception));

            var act = () => _sut.GetAllAsync();

            var thrown = await act.Should().ThrowAsync<InvalidOperationException>();
            thrown.Which.Should().BeSameAs(exception);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
        {
            var userId = Guid.NewGuid();
            var expectedUser = new Users.Api.Models.User { Id = userId, FullName = "John Doe" };
            _userRepository.GetByIdAsync(userId).Returns(expectedUser);

            var result = await _sut.GetByIdAsync(userId);

            result.Should().BeEquivalentTo(expectedUser);
            await _userRepository.Received(1).GetByIdAsync(userId);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
        {
            var userId = Guid.NewGuid();
            _userRepository.GetByIdAsync(userId).Returns(Task.FromResult<Users.Api.Models.User?>(null));

            var result = await _sut.GetByIdAsync(userId);

            result.Should().BeNull();
            await _userRepository.Received(1).GetByIdAsync(userId);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldRethrow_WhenRepositoryThrows()
        {
            var userId = Guid.NewGuid();
            var exception = new InvalidOperationException("Repository failure");
            _userRepository.GetByIdAsync(userId).Returns(Task.FromException<Users.Api.Models.User?>(exception));

            var act = () => _sut.GetByIdAsync(userId);

            var thrown = await act.Should().ThrowAsync<InvalidOperationException>();
            thrown.Which.Should().BeSameAs(exception);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task CreateAsync_ShouldReturnRepositoryResult(bool expectedResult)
        {
            //var user = new Users.Api.Models.User { Id = Guid.NewGuid(), FullName = "John Doe" };

            // mock réaliste avec Boger et la classe Userfake qui contient les rules.
            var user = new UserFake()
                .Generate();
            _userRepository.CreateAsync(user).Returns(expectedResult);

            var result = await _sut.CreateAsync(user);

            result.Should().Be(expectedResult);
            await _userRepository.Received(1).CreateAsync(user);
        }

        [Fact]
        public async Task CreateAsync_ShouldRethrow_WhenRepositoryThrows()
        {
            var user = new Users.Api.Models.User { Id = Guid.NewGuid(), FullName = "John Doe" };
            var exception = new InvalidOperationException("Repository failure");
            _userRepository.CreateAsync(user).Returns(Task.FromException<bool>(exception));

            var act = () => _sut.CreateAsync(user);

            var thrown = await act.Should().ThrowAsync<InvalidOperationException>();
            thrown.Which.Should().BeSameAs(exception);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeleteByIdAsync_ShouldReturnRepositoryResult(bool expectedResult)
        {
            var userId = Guid.NewGuid();
            _userRepository.DeleteByIdAsync(userId).Returns(expectedResult);

            var result = await _sut.DeleteByIdAsync(userId);

            result.Should().Be(expectedResult);
            await _userRepository.Received(1).DeleteByIdAsync(userId);
        }

        [Fact]
        public async Task DeleteByIdAsync_ShouldRethrow_WhenRepositoryThrows()
        {
            var userId = Guid.NewGuid();
            var exception = new InvalidOperationException("Repository failure");
            _userRepository.DeleteByIdAsync(userId).Returns(Task.FromException<bool>(exception));

            var act = () => _sut.DeleteByIdAsync(userId);

            var thrown = await act.Should().ThrowAsync<InvalidOperationException>();
            thrown.Which.Should().BeSameAs(exception);
        }
    }
}
