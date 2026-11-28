var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseExceptionHandler("/Home/Error"); // 1
app.UseStaticFiles();                   // 2
app.UseRouting();                       // 3
app.UseAuthorization();                 // 4

// specific route FIRST
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{id:int}",
    defaults: new { controller = "Products", action = "Details" });

// general route LAST
app.MapControllerRoute(                 // 5
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
