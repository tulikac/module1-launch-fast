using Caldova.PartnerPortal.Models;
using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class OrdersModel(OrderStore orders) : PageModel
{
    public IReadOnlyList<Order> Orders { get; private set; } = [];

    public void OnGet() => Orders = orders.GetRecent();

    public IActionResult OnPostReorder(string id)
    {
        if (orders.Find(id) is not { } original)
        {
            TempData["ReorderMessage"] = $"Order {id} could not be found. Please place it again from the order form.";
            return RedirectToPage();
        }

        var reorder = orders.Add(original with
        {
            OrderNumber = orders.NextOrderNumber(),
            PlacedAt = DateTimeOffset.UtcNow,
        });

        TempData[ConfirmationModel.LastOrderKey] = System.Text.Json.JsonSerializer.Serialize(reorder);
        return RedirectToPage("/Confirmation", new { id = reorder.OrderNumber });
    }
}
