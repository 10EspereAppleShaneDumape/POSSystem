using Microsoft.AspNetCore.Mvc;

namespace POSSystem1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");
            else if (User.IsInRole("Cashier"))
                return RedirectToAction("Create", "Sales");
            else if (User.IsInRole("Staff"))
                return RedirectToAction("Index", "Sales");
        }
        return View();
    }
}
