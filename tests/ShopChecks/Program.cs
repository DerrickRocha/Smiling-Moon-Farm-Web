using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmilingMoonFarmWeb;
using SmilingMoonFarmWeb.Apis;
using SmilingMoonFarmWeb.Controllers;
using SmilingMoonFarmWeb.Entities;
using SmilingMoonFarmWeb.Models;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

var handler = new RecordingHandler();
var api = new ProductsApi(new TestClientFactory(handler));
var service = new ProductsService(api);
var page = await service.GetProducts(2, 1);
Check(handler.Path == "/websiteproducts/all" && handler.Method == HttpMethod.Get, "Catalog endpoint and method");
using (var body = JsonDocument.Parse(handler.Body!))
{
    Check(body.RootElement.GetProperty("page").GetInt32() == 2, "Catalog page forwarded");
    Check(body.RootElement.GetProperty("pageSize").GetInt32() == 1, "Catalog page size forwarded");
}
Check(page.Products.Single().Name == "Second" && page.Products.Single().Images.Single().Url == "image.jpg", "Products mapped");
Check(page.HasMore, "More pages indicated by total count");
await service.GetFeaturedProducts();
Check(handler.Path == "/websiteproducts/featured", "Featured endpoint unchanged");
Check(!new ProductPage([], 1, 1, 5).HasMore, "Empty page stops pagination");
Check(!new ProductPage([new Product(1, [], 0, "Last")], 5, 1, 5).HasMore, "Last page stops pagination");
Check(!new ProductPage([new Product(1, [], 0, "Last")], int.MaxValue, 100, int.MaxValue).HasMore, "Page arithmetic does not overflow");

var controller = new ShopController(service) { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };
var initial = (ViewResult)await controller.Index(0, 1000);
var initialPage = (ProductPage)initial.Model!;
Check(initialPage.Page == 1 && initialPage.PageSize == 100, "Initial pagination normalized");
Check(await controller.Products(0, 20) is BadRequestResult, "Invalid page rejected");
Check(await controller.Products(1, 101) is BadRequestResult, "Oversized page rejected");
var partial = (PartialViewResult)await controller.Products(2, 1);
Check(partial.ViewName == "_ProductCards" && controller.Response.Headers["X-Has-More"] == "true", "Partial returns continuation status");
handler.Fail = true;
try
{
    await controller.Products(2, 1);
    throw new Exception("Catalog failure was swallowed");
}
catch (HttpRequestException) { }
Console.WriteLine("Shop server checks passed.");

sealed class TestClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new(handler, false) { BaseAddress = new Uri("http://localhost/") };
}

sealed class RecordingHandler : HttpMessageHandler
{
    public string? Path { get; private set; }
    public string? Body { get; private set; }
    public HttpMethod? Method { get; private set; }
    public bool Fail { get; set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Path = request.RequestUri!.AbsolutePath;
        Method = request.Method;
        Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        if (Fail) return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"items":[{"id":2,"name":"Second","basePriceCents":500,"productImages":[{"imageUrl":"image.jpg"}]}],"page":2,"pageSize":1,"totalCount":3}""", Encoding.UTF8, "application/json")
        };
    }
}
