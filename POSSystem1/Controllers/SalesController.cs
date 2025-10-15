using POSSystem1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace POSSystem1.Controllers;

[Authorize]
public class SalesController : Controller
{
    private readonly POSDbContext _context;

    public SalesController(POSDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Receipt()
    {
        var sales = await _context.Sales
            .Include(s => s.SaleItems)
            .ThenInclude(si => si.Product)
            .Include(s => s.User)
            .OrderByDescending(s => s.Date)
            .ToListAsync();

        return View(sales);
    }


    [Authorize(Roles = "Admin,Cashier")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _context.Products.Where(p => p.Quantity > 0).ToListAsync();
        return View();
    }

    [Authorize(Roles = "Admin,Cashier")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int[] productIds, int[] quantities)
    {
        if (productIds.Length != quantities.Length)
        {
            ModelState.AddModelError("", "Products and quantities do not match.");
            ViewBag.Products = await _context.Products.ToListAsync();
            return View();
        }

        var sale = new Sale
        {
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value,
            Date = DateTime.Now,
            TotalAmount = 0,
            SaleItems = new List<SaleItem>()
        };

        for (int i = 0; i < productIds.Length; i++)
        {
            var product = await _context.Products.FindAsync(productIds[i]);
            if (product != null && quantities[i] > 0)
            {
                var saleItem = new SaleItem
                {
                    ProductId = product.ProductId,
                    Quantity = quantities[i],
                    Subtotal = product.Price * quantities[i]
                };

                sale.TotalAmount += saleItem.Subtotal;
                sale.SaleItems.Add(saleItem);

                product.Quantity -= quantities[i];
                _context.Products.Update(product);
            }
        }

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Sale completed successfully!";
        return RedirectToAction(nameof(Index));
    }

}