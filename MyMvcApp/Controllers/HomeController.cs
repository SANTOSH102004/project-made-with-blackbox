using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using System.Collections.Generic;

namespace MyMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop for developers", Price = 1299.99m, Category = "Electronics" },
            new Product { Id = 2, Name = "Smartphone", Description = "Latest smartphone with amazing camera", Price = 899.99m, Category = "Electronics" },
            new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling wireless headphones", Price = 249.99m, Category = "Accessories" },
            new Product { Id = 4, Name = "Coffee Mug", Description = "Developer-themed coffee mug", Price = 15.99m, Category = "Merchandise" },
            new Product { Id = 5, Name = "Smart Watch", Description = "Advanced fitness and health tracking", Price = 399.99m, Category = "Electronics" },
            new Product { Id = 6, Name = "Mechanical Keyboard", Description = "RGB gaming keyboard with custom switches", Price = 179.99m, Category = "Accessories" },
            new Product { Id = 7, Name = "Webcam", Description = "4K streaming camera with auto-focus", Price = 149.99m, Category = "Electronics" },
            new Product { Id = 8, Name = "Desk Mat", Description = "Large RGB gaming desk mat", Price = 39.99m, Category = "Accessories" }
        };

        return View("Index_Enhanced", products);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
