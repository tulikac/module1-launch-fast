using Caldova.PartnerPortal.Models;

namespace Caldova.PartnerPortal.Services;

/// <summary>
/// Fictional specialty medicines used for the demo. Data is in memory so the app has no external dependencies.
/// </summary>
public sealed class ProductRepository
{
    private static readonly IReadOnlyList<Product> Products =
    [
        new("CSD-1001", "Velanimab 150 mg/mL Prefilled Pen", "Immunology", "2 x 1 mL pens", "Refrigerated 2–8 °C", 1840.00m, 120),
        new("CSD-1002", "Oncoretin 40 mg Tablets", "Oncology", "30 tablets", "Room temperature", 2650.00m, 64),
        new("CSD-1003", "Hemaclor 500 IU Injection Kit", "Hematology", "1 vial + diluent", "Refrigerated 2–8 °C", 980.00m, 210),
        new("CSD-1004", "Neurovast 25 mg Capsules", "Neurology", "28 capsules", "Room temperature", 715.00m, 300),
        new("CSD-1005", "Respizan 100 mcg Inhaler", "Respiratory", "1 inhaler, 120 doses", "Room temperature", 142.50m, 540),
        new("CSD-1006", "Dermalix 2% Topical Gel", "Dermatology", "60 g tube", "Room temperature", 96.00m, 410),
        new("CSD-1007", "Cardiolen 10 mg/mL Infusion", "Cardiology", "10 x 5 mL vials", "Refrigerated 2–8 °C", 1225.00m, 75),
        new("CSD-1008", "Rarexa 300 mg Enzyme Therapy", "Rare Disease", "1 vial", "Frozen −20 °C", 8400.00m, 12),
    ];

    public IReadOnlyList<Product> GetAll() => Products;

    public Product? Find(string? sku) =>
        Products.FirstOrDefault(p => string.Equals(p.Sku, sku, StringComparison.OrdinalIgnoreCase));
}
