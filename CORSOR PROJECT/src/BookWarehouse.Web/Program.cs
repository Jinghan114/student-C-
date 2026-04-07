var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var catalogBase = builder.Configuration["CatalogApi:BaseUrl"] ?? "http://localhost:5100";
builder.Services.AddHttpClient("Catalog", c =>
{
    c.BaseAddress = new Uri(catalogBase.TrimEnd('/') + "/");
    c.DefaultRequestHeaders.Accept.ParseAdd("application/json");
});

var app = builder.Build();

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
