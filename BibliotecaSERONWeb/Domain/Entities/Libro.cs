using System;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Entities
{
 public class Libro
 {
 public int Id { get; set; }

 [Required]
 [StringLength(250)]
 public string Titulo { get; set; } = string.Empty;

 [Required]
 [StringLength(150)]
 public string ISBN { get; set; } = string.Empty;

 [StringLength(150)]
 public string? Editorial { get; set; }

 public DateTime? FechaPublicacion { get; set; }

 [Range(0,99999.99)]
 public decimal? Precio { get; set; }

 [StringLength(100)]
 public string? Genero { get; set; }

 public bool IsAvailable { get; set; } = true;

 public int AutorId { get; set; }
 public Autor? Autor { get; set; }
 }
}