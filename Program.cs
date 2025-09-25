using Agriculture_Web.Lib;
using Agriculture_Web.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("default", c =>
{
    c.Timeout = TimeSpan.FromMinutes(1);
    c.BaseAddress = new Uri(GlobalVariables.ApiBaseUrl);
});

builder.Services.AddScoped<ICallApi>(sp =>
    new Call_Api(sp.GetRequiredService<IHttpClientFactory>(), "default"));
builder.Services.AddScoped<IS_ProductService, S_ProductService>();
builder.Services.AddScoped<IS_CategoryService, S_CategoryService>(); 
builder.Services.AddScoped<IS_NewsService, S_NewsService>();
builder.Services.AddScoped<IS_ContactService, S_ContactService>();
builder.Services.AddMemoryCache();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var productService = scope.ServiceProvider.GetRequiredService<IS_ProductService>();
    await productService.GetAllCachedProductsAsync(GlobalVariables.supplierID, 50);
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});


app.Run();