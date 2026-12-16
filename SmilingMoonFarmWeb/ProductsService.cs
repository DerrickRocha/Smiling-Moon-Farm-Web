using SmilingMoonFarmWeb.Apis;
using SmilingMoonFarmWeb.Entities;
using SmilingMoonFarmWeb.Network;

namespace SmilingMoonFarmWeb;

public interface IProductsService
{
    public Task<List<FeaturedProduct>> GetFeaturedProducts();
    Task<List<Product>> GetProducts(int page, int pageSize);
}

public class ProductsService(IProductsApi api) : IProductsService
{
    public async Task<List<FeaturedProduct>> GetFeaturedProducts()
    {
        try
        {
            var apiProducts = await api.GetProducts(1, 3);
            return ToFeaturedProducts(apiProducts.Items ?? []);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return [];
        }
    }

    public async Task<List<Product>> GetProducts(int page, int pageSize)
    {
        try
        {
            var apiProducts = await api.GetProducts(1, 3);
            return ToProducts(apiProducts.Items ?? []);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return [];
        }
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