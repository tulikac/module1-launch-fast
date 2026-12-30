namespace Caldova.PartnerPortal.Models;

public sealed record Order
{
    public required string OrderNumber { get; init; }
    public required string PharmacyName { get; init; }
    public required string AccountNumber { get; init; }
    public required string Sku { get; init; }
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public string? Notes { get; init; }
    public DateOnly? RequestedDeliveryDate { get; init; }
    public required DateTimeOffset PlacedAt { get; init; }

    public decimal Total => UnitPrice * Quantity;
}
