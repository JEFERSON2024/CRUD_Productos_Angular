using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductosApi.Models;

[Table("productos")]
public class Producto
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(500)] public string? Descripcion { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal Precio { get; set; }
    public int Stock { get; set; }
    [Column("creado_en")] public DateTime CreadoEn { get; set; }
    [Column("actualizado_en")] public DateTime? ActualizadoEn { get; set; }
}
