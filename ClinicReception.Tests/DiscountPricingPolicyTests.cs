using ClinicReception.Core.Domain;
using ClinicReception.Core.Policies;

namespace ClinicReception.Tests;

public class DiscountPricingPolicyTests
{
    [Fact]
    public void Constructor_NegativeDiscount_ThrowsException()
    {
        // Arrange
        decimal discountRate = -0.01m;

        // Act
        var action = () => new DiscountPricingPolicy(discountRate);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void PriceOf_ZeroDiscount_ReturnsFullAmount()
    {
        // Arrange
        var policy = new DiscountPricingPolicy(0m);
        var line = new OrderLine("SERVICE-1", 2, 200m);

        // Act
        decimal result = policy.PriceOf(line);

        // Assert
        Assert.Equal(400m, result);
    }

    [Fact]
    public void PriceOf_FivePercentDiscount_ReturnsReducedAmount()
    {
        // Arrange
        var policy = new DiscountPricingPolicy(0.05m);
        var line = new OrderLine("SERVICE-2", 2, 200m);

        // Act
        decimal result = policy.PriceOf(line);

        // Assert
        Assert.Equal(380m, result);
    }

    [Fact]
    public void Constructor_DiscountBelowOne_ReturnsPolicy()
    {
        // Arrange
        decimal discountRate = 0.9999m;

        // Act
        var policy = new DiscountPricingPolicy(discountRate);

        // Assert
        Assert.NotNull(policy);
    }

    [Fact]
    public void Constructor_DiscountEqualToOne_ThrowsException()
    {
        // Arrange
        decimal discountRate = 1m;

        // Act
        var action = () => new DiscountPricingPolicy(discountRate);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_DiscountAboveOne_ThrowsException()
    {
        // Arrange
        decimal discountRate = 1.01m;

        // Act
        var action = () => new DiscountPricingPolicy(discountRate);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }
}
