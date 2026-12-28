using Microsoft.AspNetCore.Mvc;
using SmilingMoonFarmWeb.Entities;

namespace SmilingMoonFarmWeb.Views.Components.FeaturedProductCard;

public class FeaturedProductCardViewComponent: ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(FeaturedProduct product)
    {
        return View(product);
    }
}