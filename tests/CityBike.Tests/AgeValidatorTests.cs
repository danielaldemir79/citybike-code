using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorTests
{
    private readonly AgeValidator _validator = new();

    [Fact]
    public void IsAdult_Turns18Tomorrow_ReturnsFalse()
    {
        DateOnly birthDate = new(2008, 3, 20);
        DateOnly today = new(2026, 3, 19);

        bool result = _validator.IsAdult(birthDate, today);

        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18Today_ReturnsTrue()
    {
        DateOnly birthDate = new(2008, 3, 19);
        DateOnly today = new(2026, 3, 19);

        bool result = _validator.IsAdult(birthDate, today);

        Assert.True(result);
    }

    [Fact]
    public void IsAdult_Turned18Yesterday_ReturnsTrue()
    {
        DateOnly birthDate = new(2008, 3, 18);
        DateOnly today = new(2026, 3, 19);

        bool result = _validator.IsAdult(birthDate, today);

        Assert.True(result);
    }
}