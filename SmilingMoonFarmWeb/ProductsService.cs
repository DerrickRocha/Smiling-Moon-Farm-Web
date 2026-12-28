using SmilingMoonFarmWeb.Apis;
using SmilingMoonFarmWeb.Entities;
using SmilingMoonFarmWeb.Network;
using SmilingMoonFarmWeb.Models;

namespace SmilingMoonFarmWeb;

public interface IProductsService
{
    public Task<List<FeaturedProduct>> GetFeaturedProducts();
    Task<ProductPage> GetProducts(int page, int pageSize);
}

public class ProductsService(IProductsApi api) : IProductsService
{
    public async Task<List<FeaturedProduct>> GetFeaturedProducts()
    {
        try
        {
            var apiProducts = await api.GetFeaturedProducts();
            return ToFeaturedProducts(apiProducts.Items ?? []);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return [];
        }
    }

    public async Task<ProductPage> GetProducts(int page, int pageSize)
    {
        var apiProducts = await api.GetProducts(page, pageSize);
        return new ProductPage(ToProducts(apiProducts.Items ?? []), page, pageSize, apiProducts.TotalCount);
    }

    private List<Product> ToProducts(List<NetworkProduct> networkProducts)
    {
        var products = new List<Product>();
        foreach (var networkProduct in networkProducts)
        {
            var images = networkProduct.ProductImages.Select(pi => new Image(pi.ImageUrl)).ToList();
            products.Add(
                new Product(
                    networkProduct.Id,
                    images,
                    networkProduct.BasePriceCents,
                    networkProduct.Name
                )
            );
        }

        return products;
    }

    private List<FeaturedProduct> ToFeaturedProducts(List<NetworkProduct> networkProducts)
    {
        var products = new List<FeaturedProduct>();
        foreach (var networkProduct in networkProducts)
        {
            var imageUrl = networkProduct.ProductImages.Any() ? networkProduct.ProductImages.First().ImageUrl : "";
            products.Add(
                new FeaturedProduct(
                    networkProduct.Id,
                    networkProduct.Name,
                    imageUrl,
                    networkProduct.BasePriceCents
                )
            );
        }

        return products;
    }
}