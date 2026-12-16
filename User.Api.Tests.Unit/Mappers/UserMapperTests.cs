using FluentAssertions;
using User.Api.Tests.Unit.Services.Fakers;
using Users.Api.Contracts;
using Users.Api.Mappers;

namespace User.Api.Tests.Unit.Mappers;

public class UserMapperTests
{
    [Fact]
    public void ToUserResponse_ShouldMapUserProperties()
    {
        var user = new UserFake().Generate();

        var response = user.ToUserResponse();

        response.Should().BeEquivalentTo(new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName
        });
    }
}
