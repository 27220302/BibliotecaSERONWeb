using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Entities
{
 public class UsuarioBiblioteca
 {
 public int Id { get; set; }

 [Required]
 [StringLength(150)]
 public string Nombre { get; set; } = string.Empty;

 [Required]
 [EmailAddress]
 [StringLength(250)]
 public string Email { get; set; } = string.Empty;

 [StringLength(20)]
 public string? Telefono { get; set; }

 public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

 // Relación: un usuario puede tener muchos préstamos
 public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
 }
}