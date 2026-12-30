using Caldova.PartnerPortal.Models;
using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class ConfirmationModel(OrderStore orders) : PageModel
{
    public const string LastOrderKey = "LastOrder";

    public Order Order { get; private set; } = null!;

    public IActionResult OnGet(string id)
    {
        // Orders live in memory per instance. When scaled out, the redirect may reach another instance,
        // so fall back to the copy passed through TempData before giving up.
        var order = orders.Find(id) ?? FromTempData(id);
        if (order is null)
        {
            return RedirectToPage("/Orders");
        }

        Order = order;
        return Page();
    }

    private Order? FromTempData(string id) =>
        TempData[LastOrderKey] is string json
        && System.Text.Json.JsonSerializer.Deserialize<Order>(json) is { } order
        && string.Equals(order.OrderNumber, id, StringComparison.OrdinalIgnoreCase)
            ? order
            : null;
}
