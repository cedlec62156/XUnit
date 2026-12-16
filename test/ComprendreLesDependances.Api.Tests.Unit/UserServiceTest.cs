using ComprendreLesDependances.Api.Models;
using ComprendreLesDependances.Api.Repositories;
using ComprendreLesDependances.Api.Services;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprendreLesDependances.Api.Tests.Unit
{
    public class UserServiceTest
    {
        private readonly UserService _sut;

        public UserServiceTest()
        {
            _sut = new UserService(_userRepository);
        }
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>(); // Mock de IUserRepository avec le package NSubsitute.

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoUsersExist()
        {
            // Arrange.
            _userRepository.GetAllAsync().Returns(Array.Empty<User>()); // Configure le mock pour retourner une liste vide.
            // Act.
            var users = await _sut.GetAllAsync();
            // Assert.
            users.Should().BeEmpty();
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnAList_WhenUsersExist()
        {
            // Arrange.
            var expectedUsers = new List<User>()
            {
                new User()
                {
                    FullName = "Test1",
                    Id = Guid.NewGuid()
                },
                new User()
                {
                    FullName = "Test2",
                    Id = Guid.NewGuid()
                }
            };
            _userRepository.GetAllAsync().Returns(expectedUsers); // Configure le mock pour retourner la liste d'utilisateurs.
            // Act.
            var users = await _sut.GetAllAsync();
            // Assert.
            users.Should().NotBeEmpty();
            users.Should().HaveCount(2);
            users.Should().BeEquivalentTo(expectedUsers);
        }
    }
}