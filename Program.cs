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
builder.Services.AddMemoryCache();

// 2. Build app
var app = builder.Build();

// 3. Preload cache ngay khi app khởi động
using (var scope = app.Services.CreateScope())
{
    var productService = scope.ServiceProvider.GetRequiredService<IS_ProductService>();
    await productService.GetAllCachedProductsAsync(0, 200);
}

// 4. Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();