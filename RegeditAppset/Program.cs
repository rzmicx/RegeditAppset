using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting; 

var builder = WebApplication.CreateBuilder(args);

var appSettingsPath = Path.Combine(builder.Environment.ContentRootPath, "AppSettings.json");
builder.Services.AddSingleton(new AppSettingsService(appSettingsPath));
builder.Services.AddSingleton<RegistryService>();
builder.Services.AddControllersWithViews();
var app = builder.Build();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AppSettings}/{action=Index}/{id?}");
app.Run();
