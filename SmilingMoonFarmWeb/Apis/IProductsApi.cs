using SmilingMoonFarmWeb.Network;

namespace SmilingMoonFarmWeb.Apis;

public interface IProductsApi
{
    Task<NetworkProducts> GetFeaturedProducts();
    Task<NetworkProducts> GetProducts(int page, int pageSize);
}

public class ProductsApi(IHttpClientFactory factory) : IProductsApi
{
    
    public async Task<NetworkProducts> GetFeaturedProducts()
    {
        var client = factory.CreateClient("AswApiClient");
        using var response = await client.GetAsync("websiteproducts/featured");
        response.EnsureSuccessStatusCode();
        var networkProducts = await response.Content.ReadFromJsonAsync<NetworkProducts>();
        return networkProducts ?? throw new Exception("NetworkProducts null");
    }

    public async Task<NetworkProducts> GetProducts(int page, int pageSize)
    {
        var client = factory.CreateClient("AswApiClient");
        // The catalog endpoint accepts pagination in a JSON body on its GET request.
        using var request = new HttpRequestMessage(HttpMethod.Get, "websiteproducts/all")
        {
            Content = JsonContent.Create(new { page, pageSize })
        };
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var networkProducts = await response.Content.ReadFromJsonAsync<NetworkProducts>();
        return networkProducts ?? throw new Exception("NetworkProducts null");
    }
    
}