using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;
using ProductosApi.DTOs;
using ProductosApi.Models;

namespace ProductosApi.Services;

public interface IProductoService
{
    Task<List<ProductoDto>> ObtenerTodos();
    Task<ProductoDto?> ObtenerPorId(int id);
    Task<ProductoDto> Crear(ProductoEntrada entrada);
    Task<ProductoDto?> Actualizar(int id, ProductoEntrada entrada);
    Task<bool> Eliminar(int id);
}

public class ProductoService(AppDbContext db) : IProductoService
{
    private static ProductoDto Map(Producto p) => new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock);
    public async Task<List<ProductoDto>> ObtenerTodos() => await db.Productos.AsNoTracking().OrderBy(p => p.Id).Select(p => new ProductoDto(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock)).ToListAsync();
    public async Task<ProductoDto?> ObtenerPorId(int id) { var p = await db.Productos.FindAsync(id); return p is null ? null : Map(p); }
    public async Task<ProductoDto> Crear(ProductoEntrada e) { var p = new Producto { Nombre=e.Nombre.Trim(), Descripcion=e.Descripcion?.Trim(), Precio=e.Precio, Stock=e.Stock }; db.Productos.Add(p); await db.SaveChangesAsync(); return Map(p); }
    public async Task<ProductoDto?> Actualizar(int id, ProductoEntrada e) { var p=await db.Productos.FindAsync(id); if(p is null)return null; p.Nombre=e.Nombre.Trim(); p.Descripcion=e.Descripcion?.Trim(); p.Precio=e.Precio; p.Stock=e.Stock; await db.SaveChangesAsync(); return Map(p); }
    public async Task<bool> Eliminar(int id) { var p=await db.Productos.FindAsync(id); if(p is null)return false; db.Productos.Remove(p); await db.SaveChangesAsync(); return true; }
}
