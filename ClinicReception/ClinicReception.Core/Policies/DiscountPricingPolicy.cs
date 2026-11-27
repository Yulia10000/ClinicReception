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
        decimal discount = decimal.Round(line.Amount * _discountRate, 2);

        if (discount > MaxDiscount)
        {
            discount = MaxDiscount;
        }

        return line.Amount - discount;
    }
}
