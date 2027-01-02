using SmilingMoonFarmWeb;
using SmilingMoonFarmWeb.Apis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RecaptchaSettings>(settings =>
    {
        settings.SecretKey = "6LeUlSMsAAAAAP3Z0WBHfJd2MJ7siI3pdpXaFRTj";
        settings.SiteKey = "6LeUlSMsAAAAAOZHNyIOE4yq-vigI1rn8f_y8jBM";
    }
);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient(
    "AswApiClient",
    client =>
    {
        client.BaseAddress = new Uri("http://localhost:5100/");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", "2");
    }
);
builder.Services.AddSingleton<IProductsApi, ProductsApi>();
builder.Services.AddScoped<IProductsService, ProductsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();