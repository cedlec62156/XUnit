
using FluentAssertions;

namespace CalculatriceLib.Tests.Unit;
public class CalculatriceTests
{
    private readonly Calculatrice _sut = new();


    [Theory]
    [InlineData(5, 5, 10)]
    [InlineData(-5, 5, 0)]
    [InlineData(-15, -5, -20)]
    public void Additionner_ShouldAddTwoNumbers_WhenToNumbersAreIntegers(int a, int b, int expected)
    {
        //Act
        var result = _sut.Additionner(a, b);

        //Asert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(5, 5, 0)]
    [InlineData(15, 5, 10)]
    [InlineData(-5, -5, 0)]
    [InlineData(-15, -5, -10)]
    [InlineData(5, 10, -5)]
    public void Soustraire_ShouldSoustraireTwoNumbers_WhenToNumbersAreIntegers(int a, int b, int expected)
    {
        //Act
        var result = _sut.Soustraire(a, b);

        //Asert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(5, 5, 25)]
    [InlineData(50, 0, 0)]
    [InlineData(-5, 5, -25)]
    public void Multiplier_ShouldMultiplierTwoNumbers_WhenToNumbersAreIntegers(int a, int b, int expected)
    {
        //Act
        var result = _sut.Multiplier(a, b);

        //Asert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(5, 5, 1)]
    [InlineData(15, 5, 3)]
    [InlineData(-5, 0, 0, Skip = "Division par 0")]
    public void Diviser_ShouldDiviserTwoNumbers_WhenToNumbersAreIntegers(int a, int b, int expected)
    {
        //Act
        var result = _sut.Diviser(a, b);

        //Asert
        Assert.Equal(expected, result);
    }
}
