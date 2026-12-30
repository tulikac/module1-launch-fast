using System.Collections.Concurrent;
using Caldova.PartnerPortal.Models;

namespace Caldova.PartnerPortal.Services;

/// <summary>
/// In-memory order store. Each instance keeps its own orders, which is fine for the demo and
/// avoids any database dependency. Seed orders exist so the order history is never empty.
/// </summary>
public sealed class OrderStore
{
    private readonly ConcurrentDictionary<string, Order> _orders = new(StringComparer.OrdinalIgnoreCase);
    private int _sequence = 10040;

    public OrderStore(ProductRepository products)
    {
        Seed(products, "Northgate Community Pharmacy", "PH-20417", "CSD-1001", 4, TimeSpan.FromDays(6));
        Seed(products, "St. Brigid Oncology Clinic", "CL-31022", "CSD-1002", 2, TimeSpan.FromDays(3));
        Seed(products, "Harbourview Pharmacy", "PH-20988", "CSD-1005", 24, TimeSpan.FromDays(1));
    }

    public IReadOnlyList<Order> GetRecent(int count = 20) =>
        _orders.Values.OrderByDescending(o => o.PlacedAt).Take(count).ToList();

    public Order? Find(string? orderNumber) =>
        orderNumber is not null && _orders.TryGetValue(orderNumber, out var order) ? order : null;

    public string NextOrderNumber() => $"CSD-{Interlocked.Increment(ref _sequence)}";

    public Order Add(Order order)
    {
        _orders[order.OrderNumber] = order;
        return order;
    }

    private void Seed(ProductRepository products, string pharmacy, string account, string sku, int quantity, TimeSpan age)
    {
        var product = products.Find(sku)!;
        Add(new Order
        {
            OrderNumber = NextOrderNumber(),
            PharmacyName = pharmacy,
            AccountNumber = account,
            Sku = product.Sku,
            ProductName = product.Name,
            Quantity = quantity,
            UnitPrice = product.UnitPrice,
            PlacedAt = DateTimeOffset.UtcNow - age,
        });
    }
}
