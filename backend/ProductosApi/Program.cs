using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;
using ProductosApi.Models;
using ProductosApi.Services;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers(options => options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(builder.Configuration.GetConnectionString("MySql"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySql"))));
builder.Services.AddScoped<IProductoService,ProductoService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>,PasswordHasher<Usuario>>();
builder.Services.AddAntiforgery(options => { options.HeaderName="X-XSRF-TOKEN"; options.Cookie.Name=".Productos.AntiForgery"; options.Cookie.HttpOnly=true; options.Cookie.SameSite=SameSiteMode.Strict; options.Cookie.SecurePolicy=CookieSecurePolicy.SameAsRequest; });
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => {
    options.Cookie.Name="Productos.Session"; options.Cookie.HttpOnly=true; options.Cookie.SameSite=SameSiteMode.Strict; options.Cookie.SecurePolicy=CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan=TimeSpan.FromMinutes(30); options.SlidingExpiration=true;
    options.Events.OnRedirectToLogin=context => { context.Response.StatusCode=StatusCodes.Status401Unauthorized; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied=context => { context.Response.StatusCode=StatusCodes.Status403Forbidden; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
var app=builder.Build();
app.UseExceptionHandler(error => error.Run(async context => { context.Response.StatusCode=500; await context.Response.WriteAsJsonAsync(new {message="Error interno del servidor."}); }));
app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
// Cuenta inicial de demostración: admin / Admin123! (cambiar en producción).
using(var scope=app.Services.CreateScope()) {
    var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    if(!await db.Usuarios.AnyAsync()) {
        var user=new Usuario { Username="admin", Activo=true };
        user.PasswordHash=scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>().HashPassword(user,"Admin123!");
        db.Usuarios.Add(user); await db.SaveChangesAsync();
    }
}
app.Run();
