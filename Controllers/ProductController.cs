using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementApp.Data;


[Authorize(Roles = "Admin,Manager")]
public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDataProtector _protector;

    public ProductController(ApplicationDbContext context, IDataProtectionProvider provider)
    {
        _context = context;
        _protector = provider.CreateProtector("ProductPriceProtector");
    }

    // GET: /Product
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.ToListAsync();

        // decrypt prices for display
        foreach (var p in products)
        {
            if (!string.IsNullOrEmpty(p.ProtectedPrice))
            {
                var unprotected = _protector.Unprotect(p.ProtectedPrice);
                p.Price = decimal.Parse(unprotected);
            }
        }
        return View(products);
    }

    // GET: Create (Admin only)
    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    // POST: Create
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);

        product.ProtectedPrice = _protector.Protect(product.Price.ToString());
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Product \"{product.Name}\" has been successfully created!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Edit (Admin & Manager)
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        if (!string.IsNullOrEmpty(product.ProtectedPrice))
            product.Price = decimal.Parse(_protector.Unprotect(product.ProtectedPrice));

        return View(product);
    }

    // POST: Edit
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.Name = model.Name;
        product.ProtectedPrice = _protector.Protect(model.Price.ToString());

        _context.Products.Update(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Product \"{product.Name}\" has been successfully updated!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Delete confirmation (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        if (!string.IsNullOrEmpty(product.ProtectedPrice))
            product.Price = decimal.Parse(_protector.Unprotect(product.ProtectedPrice));

        return View(product);
    }

    // POST: Delete
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Product \"{product.Name}\" has been deleted!";
        return RedirectToAction(nameof(Index));
    }
}
