using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;
using ProductosApi.DTOs;
using ProductosApi.Models;

namespace ProductosApi.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AppDbContext db, IAntiforgery antiforgery, IPasswordHasher<Usuario> hasher) : ControllerBase
{
    [HttpGet("csrf")]
    public IActionResult Csrf() { var tokens=antiforgery.GetAndStoreTokens(HttpContext); Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions { HttpOnly=false, SameSite=SameSiteMode.Strict, Secure=HttpContext.Request.IsHttps, IsEssential=true }); return Ok(new { token="ready" }); }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginEntrada entrada)
    {
        var usuario=await db.Usuarios.SingleOrDefaultAsync(u=>u.Username==entrada.Username && u.Activo);
        if(usuario is null || hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, entrada.Password)==PasswordVerificationResult.Failed)
            return Unauthorized(new { message="Usuario o contraseña incorrectos." });
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var claims=new[] { new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), new Claim(ClaimTypes.Name, usuario.Username) };
        var identity=new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return Ok(new { username=usuario.Username });
    }

    [HttpGet("me"), Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Me() => Ok(new { username=User.Identity?.Name });

    [HttpPost("logout"), Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return Ok(new { message="Sesión cerrada." }); }
}
