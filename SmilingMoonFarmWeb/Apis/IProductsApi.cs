using SmilingMoonFarmWeb.Network;

namespace SmilingMoonFarmWeb.Apis;

public interface IProductsApi
{
    public Task<NetworkProducts> GetProducts(int pageCount, int pageSize);
}

public class ProductsApi(IHttpClientFactory factory) : IProductsApi
{
    
    public async Task<NetworkProducts> GetProducts(int pageCount, int pageSize)
    {
        var client = factory.CreateClient("AswApiClient");
        var response = await client.GetAsync($"websiteproducts/featured");
        response.EnsureSuccessStatusCode();
        var networkProducts = await response.Content.ReadFromJsonAsync<NetworkProducts>();
        return networkProducts ?? throw new Exception("NetworkProducts null");
    }
    
}