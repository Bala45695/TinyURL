using Microsoft.EntityFrameworkCore;
using YourApp.Data;
using YourApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DB
builder.Services.AddDbContext<TinyUrlDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("TinyUrlDb")));

// DI
builder.Services.AddScoped<ITinyUrlService, TinyUrlService>();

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

// MVC default pages (Home/Index etc.)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API controllers
app.MapControllers();

app.Run();
