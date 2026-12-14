using LibraryHub.Api.Services;

namespace LibraryHub.Tests;

public class FineCalculatorTests
{
    private static readonly DateTime Due = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ReturnedOnTime_NoFine() =>
        Assert.Equal(0m, FineCalculator.Calculate(Due, Due.AddHours(-1), 5m, 500m));

    [Theory]
    [InlineData(1, 5)]
    [InlineData(3, 15)]
    [InlineData(10, 50)]
    public void ReturnedLate_FinePerDay(int days, decimal expected) =>
        Assert.Equal(expected, FineCalculator.Calculate(Due, Due.AddDays(days), 5m, 500m));

    [Fact]
    public void PartialDay_RoundedUp() =>
        Assert.Equal(5m, FineCalculator.Calculate(Due, Due.AddHours(2), 5m, 500m));

    [Fact]
    public void Fine_IsCapped() =>
        Assert.Equal(500m, FineCalculator.Calculate(Due, Due.AddDays(365), 5m, 500m));

    [Fact]
    public void NegativeRate_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FineCalculator.Calculate(Due, Due, -1m, 500m));
}
