using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class CatalogueModel(CatalogClient catalog, ProductRepository products) : PageModel
{
    public CatalogResult Result { get; private set; } = new(false, null, null, null);

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Result = await catalog.GetCatalogAsync(cancellationToken);

    public bool IsOrderable(string sku) => products.Find(sku) is not null;
}
