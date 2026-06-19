using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MarcasBlancasWeb.Models;

namespace MarcasBlancasWeb.Controllers;

public class HomeController : Controller
{
    private static readonly List<Product> Products = new();

    public IActionResult Index()
    {
        return View(new ProductViewModel { Products = Products });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Products = Products;
            return View(model);
        }

        Products.Add(model.Product);
        return RedirectToAction(nameof(Index));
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
