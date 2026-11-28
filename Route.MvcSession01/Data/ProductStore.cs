using Route.MvcSession01.Models;

namespace Route.MvcSession01.Data;

// In-memory store for the demo.
public class ProductStore
{
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Laptop", Price = 15000 },
        new() { Id = 2, Name = "Mouse", Price = 350 },
        new() { Id = 3, Name = "Keyboard", Price = 750 },
        new() { Id = 4, Name = "Monitor", Price = 4200 }
    ];

    public List<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
}
