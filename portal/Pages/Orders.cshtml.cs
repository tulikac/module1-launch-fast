using Caldova.PartnerPortal.Models;
using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Caldova.PartnerPortal.Pages;

public class OrdersModel(OrderStore orders) : PageModel
{
    public IReadOnlyList<Order> Orders { get; private set; } = [];

    public void OnGet() => Orders = orders.GetRecent();
}
