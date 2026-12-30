using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class IndexModel(ProductRepository products, OrderStore orders) : PageModel
{
    public int ProductCount { get; private set; }
    public int UnitsInStock { get; private set; }
    public int ColdChainCount { get; private set; }
    public int RecentOrderCount { get; private set; }

    public void OnGet()
    {
        var all = products.GetAll();
        ProductCount = all.Count;
        UnitsInStock = all.Sum(p => p.UnitsInStock);
        ColdChainCount = all.Count(p => !p.StorageRequirement.StartsWith("Room", StringComparison.OrdinalIgnoreCase));
        RecentOrderCount = orders.GetRecent().Count;
    }
}
