using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

public class HomeController : Controller
{
    // GET /
    public IActionResult Index()
    {
        return View();
    }

    // GET /Home/Error
    public IActionResult Error()
    {
        return View();
    }
}
