using Caldova.PartnerPortal.Models;
using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class ProductsModel(ProductRepository repository) : PageModel
{
    public IReadOnlyList<Product> Products { get; private set; } = [];

    public void OnGet() => Products = repository.GetAll();
}
