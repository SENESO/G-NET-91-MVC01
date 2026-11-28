using Microsoft.AspNetCore.Mvc;
using Route.MvcSession01.Data;

namespace Route.MvcSession01.Controllers;

public class ProductsController : Controller
{
    private readonly ProductStore _store = new();

    public IActionResult Index()
    {
        var products = _store.GetAll();
        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = _store.GetById(id);
        if (product is null)
            return NotFound();

        return View(product);
    }

    public JsonResult GetProduct()
        => Json(new { Id = 1, Name = "Laptop" });

    public IActionResult Product(int id)
    {
        if (id > 100) return NotFound();
        if (id == 42) return RedirectToAction("Index");
        return Json(new { Id = id });
    }

    [NonAction]
    public void Helper() { }
}
