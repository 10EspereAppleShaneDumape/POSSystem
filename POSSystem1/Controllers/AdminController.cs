using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSSystem1.Models;
using System.Threading.Tasks;

namespace POSSystem1.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly POSDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(
    POSDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public IActionResult AddUser()
    {
        return View();
    }

    // ✅ Handle Form Submission
    [HttpPost]
    public async Task<IActionResult> AddUser(AddUserViewModel model)
    {
        // ✅ Step 3: Debug check
        Console.WriteLine("🟢 POST AddUser triggered");
        Console.WriteLine($"FullName: {model.FullName}, Email: {model.Email}, UserType: {model.UserType}");

        if (!ModelState.IsValid)
        {
            Console.WriteLine("❌ Model validation failed:");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(" - " + error.ErrorMessage);
            }
            return View(model);
        }

        Console.WriteLine("✅ Model validation passed, attempting to create user...");

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            Email = model.Email,
            UserName = model.Email,

            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            Console.WriteLine("✅ User created successfully in Identity.");

            string roleName = model.UserType.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));

            await _userManager.AddToRoleAsync(user, roleName);
            Console.WriteLine($"🟢 User assigned to role: {roleName}");

            TempData["SuccessMessage"] = $"{model.UserType} account created successfully!";
            return RedirectToAction("UserList");
        }

        Console.WriteLine("❌ User creation failed:");
        foreach (var error in result.Errors)
        {
            Console.WriteLine(" - " + error.Description);
            ModelState.AddModelError("", error.Description);
        }

        return View(model);
    }


    // ✅ Optional: View All Users
    public IActionResult UserList()
    {
        var users = _userManager.Users.ToList();
        return View(users);
    }

    public async Task<IActionResult> Dashboard()
    {
        var model = new AdminDashboardViewModel
        {
            TotalProducts = await _context.Products.CountAsync(),
            TotalSales = await _context.Sales.CountAsync(),
            TodaySales = await _context.Sales
                .Where(s => s.Date.Date == DateTime.Today)
                .SumAsync(s => s.TotalAmount),
            LowStockProducts = await _context.Products
                .Where(p => p.Quantity < 10)
                .ToListAsync(),
            RecentSales = await _context.Sales
                .Include(s => s.User)
                .OrderByDescending(s => s.Date)
                .Take(10)
                .ToListAsync()
        };

        return View(model);
    }
    public async Task<IActionResult> SalesHistory()
    {
        var sales = await _context.Sales
            .Include(s => s.User)
            .OrderByDescending(s => s.Date)
            .ToListAsync();

        return View(sales);
    }
}


    public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalSales { get; set; }
    public decimal TodaySales { get; set; }
    public IList<Product> LowStockProducts { get; set; } = new List<Product>();
    public IList<Sale> RecentSales { get; set; } = new List<Sale>();
}

