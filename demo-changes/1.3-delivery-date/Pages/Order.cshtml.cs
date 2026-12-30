using System.ComponentModel.DataAnnotations;
using Caldova.PartnerPortal.Models;
using Caldova.PartnerPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Caldova.PartnerPortal.Pages;

public class OrderModel(ProductRepository products, OrderStore orders) : PageModel
{
    [BindProperty]
    public OrderInput Input { get; set; } = new();

    public IEnumerable<SelectListItem> ProductOptions { get; private set; } = [];

    public DateOnly EarliestDeliveryDate { get; } = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);

    public void OnGet(string? sku)
    {
        if (products.Find(sku) is { } product)
        {
            Input.Sku = product.Sku;
        }

        Input.RequestedDeliveryDate = EarliestDeliveryDate;
        LoadOptions();
    }

    public IActionResult OnPost()
    {
        var product = products.Find(Input.Sku);
        if (product is null)
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Sku)}", "Choose a product.");
        }

        if (Input.RequestedDeliveryDate is { } date && (date < EarliestDeliveryDate || date > EarliestDeliveryDate.AddDays(90)))
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.RequestedDeliveryDate)}",
                $"Choose a date between {EarliestDeliveryDate:d MMM} and {EarliestDeliveryDate.AddDays(90):d MMM}.");
        }

        if (!ModelState.IsValid || product is null)
        {
            LoadOptions();
            return Page();
        }

        var order = orders.Add(new Order
        {
            OrderNumber = orders.NextOrderNumber(),
            PharmacyName = Input.PharmacyName.Trim(),
            AccountNumber = Input.AccountNumber.Trim().ToUpperInvariant(),
            Sku = product.Sku,
            ProductName = product.Name,
            Quantity = Input.Quantity,
            UnitPrice = product.UnitPrice,
            Notes = string.IsNullOrWhiteSpace(Input.Notes) ? null : Input.Notes.Trim(),
            RequestedDeliveryDate = Input.RequestedDeliveryDate,
            PlacedAt = DateTimeOffset.UtcNow,
        });

        TempData[ConfirmationModel.LastOrderKey] = System.Text.Json.JsonSerializer.Serialize(order);
        return RedirectToPage("/Confirmation", new { id = order.OrderNumber });
    }

    private void LoadOptions() =>
        ProductOptions = products.GetAll().Select(p => new SelectListItem($"{p.Name} ({p.PackSize})", p.Sku));

    public sealed class OrderInput
    {
        [Required, StringLength(100), Display(Name = "Pharmacy or clinic name")]
        public string PharmacyName { get; set; } = string.Empty;

        [Required, RegularExpression(@"^[A-Za-z]{2}-\d{5}$", ErrorMessage = "Use the format PH-12345."), Display(Name = "Account number")]
        public string AccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose a product."), Display(Name = "Product")]
        public string Sku { get; set; } = string.Empty;

        [Range(1, 500), Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        [Required(ErrorMessage = "Choose a delivery date."), DataType(DataType.Date), Display(Name = "Requested delivery date")]
        public DateOnly? RequestedDeliveryDate { get; set; }

        [StringLength(500), Display(Name = "Notes (optional)")]
        public string? Notes { get; set; }
    }
}
