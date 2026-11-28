using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

[Route("results")]
public class ResultsController : Controller
{
    // GET /results/json
    [HttpGet("json")]
    public IActionResult Json()
    {
        return Json(new { Id = 1, Name = "Laptop", Price = 15000 });
    }

    // GET /results/status/418
    [HttpGet("status/{code:int}")]
    public IActionResult Status(int code)
    {
        return StatusCode(code);
    }
}
