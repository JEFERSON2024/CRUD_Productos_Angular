using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductosApi.DTOs;
using ProductosApi.Services;

namespace ProductosApi.Controllers;

[ApiController, Route("api/productos"), Authorize]
public class ProductosController(IProductoService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<ProductoDto>>> Get() => Ok(await service.ObtenerTodos());
    [HttpGet("{id:int}")] public async Task<ActionResult<ProductoDto>> Get(int id) { var p=await service.ObtenerPorId(id); return p is null ? NotFound(new {message="Producto no encontrado."}) : Ok(p); }
    [HttpPost] public async Task<ActionResult<ProductoDto>> Post([FromBody] ProductoEntrada entrada) { var p=await service.Crear(entrada); return CreatedAtAction(nameof(Get), new {id=p.Id}, p); }
    [HttpPut("{id:int}")] public async Task<ActionResult<ProductoDto>> Put(int id,[FromBody] ProductoEntrada entrada) { var p=await service.Actualizar(id,entrada); return p is null ? NotFound(new {message="Producto no encontrado."}) : Ok(p); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await service.Eliminar(id) ? NoContent() : NotFound(new {message="Producto no encontrado."});
}
