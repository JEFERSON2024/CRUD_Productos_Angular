using System.ComponentModel.DataAnnotations;

namespace ProductosApi.DTOs;

public record ProductoDto(int Id, string Nombre, string? Descripcion, decimal Precio, int Stock);
public class ProductoEntrada
{
    [Required, StringLength(120, MinimumLength = 2)] public string Nombre { get; set; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; set; }
    [Range(typeof(decimal), "0", "99999999")] public decimal Precio { get; set; }
    [Range(0, 1000000)] public int Stock { get; set; }
}
public class LoginEntrada
{
    [Required] public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}
