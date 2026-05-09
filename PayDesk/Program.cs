using PayDesk.Models;
using PayDesk.Services.Cart;
using PayDesk.Services.Discounts;
using PayDesk.Services.Pricing;
using PayDesk.Services.Products;
using PayDesk.Services.Receipts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".PayDesk.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(45);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.AddScoped<ICartService, SessionCartService>();
builder.Services.AddScoped<IDiscountStrategyFactory, DiscountStrategyFactory>();
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddScoped<IReceiptFactory, ReceiptFactory>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();