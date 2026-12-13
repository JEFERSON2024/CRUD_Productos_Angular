using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductosApi.Models;

[Table("usuarios")]
public class Usuario
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(60)] public string Username { get; set; } = string.Empty;
    [Column("password_hash"), Required, MaxLength(255)] public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
