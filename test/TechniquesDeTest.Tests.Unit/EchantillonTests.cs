using FluentAssertions;

namespace TechniquesDeTest.Tests.Unit;
public class EchantillonTests
{
    private readonly Echantillon _sut = new();
    [Fact]
    public void StringAssertionExample()
    {
        var fullName = _sut.FullName;
        fullName.Should().Be("Sylvanas Coursevent");
        fullName.Should().NotBeNullOrEmpty();
        fullName.Should().NotBeEmpty();
        fullName.Should().StartWith("Sylvanas");
        fullName.Should().EndWith("Coursevent");
    }

    [Fact]
    public void NumberAssertionExample()
    {
        var age = _sut.Age;
        age.Should().Be(30);
        age.Should().BeGreaterThan(18);
        age.Should().BeLessThan(40);
        age.Should().BePositive();
        age.Should().BeLessThanOrEqualTo(21);
        age.Should().BeInRange(18, 40);
    }
    [Fact]
    public void DefaultFields_AreInitializedWithExpectedValues()
    {
        Assert.Equal("Sylvanas Coursevent", _sut.FullName);
        Assert.Equal(30, _sut.Age);
        Assert.Equal(new DateOnly(1993, 1, 1), _sut.DateOfBirth);
        
    }


    [Fact]
    public void AppUser_IsInitializedWithExpectedValues()
    {
        Assert.Equal("Sylvanas Coursevent", _sut.AppUser.FullName);
        Assert.Equal(30, _sut.AppUser.Age);
        Assert.Equal(new DateOnly(1993, 1, 1), _sut.AppUser.DateOfBirth);
    }

    [Fact]
    public void Users_ContainsExpectedUsersInOrder()
    {
        var users = _sut.Users.ToArray();

        Assert.Collection(
            users,
            user =>
            {
                Assert.Equal("Sylvanas Coursevent", user.FullName);
                Assert.Equal(30, user.Age);
                Assert.Equal(new DateOnly(1993, 1, 1), user.DateOfBirth);
            },
            user =>
            {
                Assert.Equal("Jaina Portvaillant", user.FullName);
                Assert.Equal(25, user.Age);
                Assert.Equal(new DateOnly(1998, 1, 1), user.DateOfBirth);
            },
            user =>
            {
                Assert.Equal("Arthas Menethil", user.FullName);
                Assert.Equal(23, user.Age);
                Assert.Equal(new DateOnly(2000, 1, 1), user.DateOfBirth);
            });
    }

    [Fact]
    public void Numbers_ContainsExpectedValuesInOrder()
    {
        Assert.Equal(new[] { 1, 5, 7, 10, 15, 20 }, _sut.Numbers);
    }
}

