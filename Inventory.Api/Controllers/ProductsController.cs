using Microsoft.AspNetCore.Mvc;
using Inventory.Api.Models;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Returns the available inventory products.
    [HttpGet]
    public IEnumerable<Product> Get()
    {
        return new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 45000, Stock = 10 },
            new Product { Id = 2, Name = "Mobile", Price = 20000, Stock = 15 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500, Stock = 25 },
            new Product { Id = 4, Name = "Mouse", Price = 800, Stock = 30 }
        };
    }
}