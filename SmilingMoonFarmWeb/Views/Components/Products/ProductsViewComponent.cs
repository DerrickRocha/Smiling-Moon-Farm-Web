using Microsoft.AspNetCore.Mvc;

namespace SmilingMoonFarmWeb.Views.Components.Products;

public class ProductsViewComponent(IProductsService service): ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int page, int pageSize)
    {
        var products = await service.GetProducts(page, pageSize);
        return View(products);
    }
}