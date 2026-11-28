using Microsoft.AspNetCore.Mvc;
using Route.MvcSession01.Data;

namespace Route.MvcSession01.Controllers;

public class ProductsController : Controller
{
    private readonly ProductStore _store = new();

    // GET /Products
    public IActionResult Index()
    {
        var products = _store.GetAll();
        return View(products);
    }

    // GET /Products/Details/2
    public IActionResult Details(int id)
    {
        var product = _store.GetById(id);
        if (product is null)
            return NotFound();     // 404

        return View(product);      // 200 + HTML
    }

    // GET /Products/GetProduct - can ONLY return JSON
    public JsonResult GetProduct()
        => Json(new { Id = 1, Name = "Laptop" });

    // GET /Products/Product/5 - the result depends on a condition
    public IActionResult Product(int id)
    {
        if (id > 100) return NotFound();
        if (id == 42) return RedirectToAction("Index");
        return Json(new { Id = id });
    }

    [NonAction]                    // NOT reachable by URL
    public void Helper() { }
}
