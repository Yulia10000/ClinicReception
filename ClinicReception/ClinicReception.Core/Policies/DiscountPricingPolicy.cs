using System;
using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Policies;

public sealed class DiscountPricingPolicy : IPricingPolicy
{
    public const decimal MaxDiscount = 150m;

    private readonly decimal _discountRate;

    public DiscountPricingPolicy(decimal discountRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(discountRate);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
            discountRate,
            1m);

        _discountRate = discountRate;
    }

    public decimal PriceOf(OrderLine line)
    {
        EnsureAmountIsValid(line.Amount);

        decimal discount = CalculateDiscount(line.Amount);

        return line.Amount - discount;
    }

    private decimal CalculateDiscount(decimal amount)
    {
        decimal rawDiscount = decimal.Round(amount * _discountRate, 2);

        return Math.Min(rawDiscount, MaxDiscount);
    }

    private static void EnsureAmountIsValid(decimal amount)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Сума не може бути від'ємною.");
        }
    }
}
