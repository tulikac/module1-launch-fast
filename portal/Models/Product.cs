namespace Caldova.PartnerPortal.Models;

public sealed record Product(
    string Sku,
    string Name,
    string Category,
    string PackSize,
    string StorageRequirement,
    decimal UnitPrice,
    int UnitsInStock);
