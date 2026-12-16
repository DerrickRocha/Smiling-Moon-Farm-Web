using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmilingMoonFarmWeb.Models;

namespace SmilingMoonFarmWeb.Controllers;

public class ShopController(IProductsService productsService): Controller
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = DefaultPageSize)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        return View(await productsService.GetProducts(page, pageSize));
    }

    [HttpGet]
    public async Task<IActionResult> Products(int page = 1, int pageSize = DefaultPageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
        {
            return BadRequest();
        }

        var products = await productsService.GetProducts(page, pageSize);
        Response.Headers["X-Has-More"] = products.HasMore ? "true" : "false";
        return PartialView("_ProductCards", products);
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}