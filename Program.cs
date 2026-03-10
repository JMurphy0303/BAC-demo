using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

bool hardened = false;

builder.Services.AddSingleton<AppConfig>(new AppConfig { Hardened = hardened });
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.LogoutPath = "/Account/Logout";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (ctx, next) =>
{
    var user = ctx.User.Identity?.Name ?? "anonymous";
    Console.WriteLine($"[LOG] {DateTime.UtcNow:u}  {ctx.Request.Method} {ctx.Request.Path}{ctx.Request.QueryString}  user={user}");
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

public class AppConfig
{
    public bool Hardened { get; set; }
}