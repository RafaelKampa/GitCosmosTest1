using System;
using System.Collections.Generic;
using System.Linq;

namespace GitCosmosSamples.Orders;

public sealed record OrderItem(string Name, decimal UnitPrice, int Quantity);

public sealed class OrderCalculator
{
    public decimal CalculateSubtotal(IEnumerable<OrderItem> items)
    {
        return items.Sum(item => item.UnitPrice * item.Quantity);
    }

    public decimal CalculateDiscount(decimal subtotal, string coupon)
    {
        return coupon.Trim().ToUpperInvariant() switch
        {
            "COSMOS10" => Math.Round(subtotal * 0.10m, 2),
            "WELCOME5" => Math.Round(subtotal * 0.05m, 2),
            _ => 0m
        };
    }

    public decimal CalculateShipping(decimal subtotal)
    {
        const decimal freeShippingThreshold = 200m;
        const decimal standardShipping = 19.90m;

        return subtotal >= freeShippingThreshold ? 0m : standardShipping;
    }

    public decimal CalculateTotal(IEnumerable<OrderItem> items, string coupon)
    {
        var subtotal = CalculateSubtotal(items);
        var discount = CalculateDiscount(subtotal, coupon);
        var shipping = CalculateShipping(subtotal);

        return Math.Max(0m, subtotal - discount + shipping);
    }

    public string DescribeOrder(decimal total, int itemCount)
    {
        return $"Order with {itemCount} items. Total: {total:F2}";
    }
}
