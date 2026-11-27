using ClinicReception.Core.Domain;
using ClinicReception.Core.Policies;

namespace ClinicReception.Tests;

public class DiscountPricingPolicyTests
{
    [Theory]
    [InlineData(0.0, 2, 200.0, 400.0)]
    [InlineData(0.05, 2, 200.0, 380.0)]
    [InlineData(0.10, 2, 200.0, 360.0)]
    [InlineData(0.25, 2, 200.0, 300.0)]
    [InlineData(0.50, 2, 200.0, 200.0)]
    [InlineData(0.9999, 2, 200.0, 0.04)]
    public void PriceOf_DifferentDiscountRates_ReturnsExpectedAmount(
        double discountRate,
        int quantity,
        double unitPrice,
        double expected)
    {
        // Arrange
        var policy = new DiscountPricingPolicy((decimal)discountRate);
        var line = new OrderLine("SERVICE-1", quantity, (decimal)unitPrice);

        // Act
        decimal actual = policy.PriceOf(line);

        // Assert
        Assert.Equal((decimal)expected, actual);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1.0)]
    [InlineData(1.0)]
    [InlineData(1.01)]
    public void Constructor_InvalidDiscountRate_ThrowsOutOfRange(
        double discountRate)
    {
        // Arrange
        var action = () => new DiscountPricingPolicy((decimal)discountRate);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(action);

        // Assert
        Assert.Equal("discountRate", exception.ParamName);
    }

    [Fact]
    public void PriceOf_LargeAmount_DiscountIsCappedAt150()
    {
        // Arrange
        var policy = new DiscountPricingPolicy(0.20m);
        var line = new OrderLine("SERVICE-2", 1, 5000m);

        // Act
        decimal actual = policy.PriceOf(line);

        // Assert
        Assert.Equal(4850m, actual);
    }
}
