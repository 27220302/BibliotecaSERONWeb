using System;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Dtos
{
 public class UpdateLibroDto
 {
 public int Id { get; set; }

 [Required(ErrorMessage = "El título es obligatorio.")]
 [StringLength(250, ErrorMessage = "El título no puede tener más de {1} caracteres.")]
 public string Titulo { get; set; } = string.Empty;

 [Required(ErrorMessage = "El ISBN es obligatorio.")]
 [StringLength(150, ErrorMessage = "El ISBN no puede tener más de {1} caracteres.")]
 public string ISBN { get; set; } = string.Empty;

 [StringLength(150, ErrorMessage = "La editorial no puede tener más de {1} caracteres.")]
 public string? Editorial { get; set; }

 public DateTime? FechaPublicacion { get; set; }

 [Range(0,99999.99, ErrorMessage = "El precio debe estar entre {1} y {2}.")]
 public decimal? Precio { get; set; }

 [Required(ErrorMessage = "Seleccione un autor.")]
 public int AutorId { get; set; }

 [StringLength(100, ErrorMessage = "El género no puede tener más de {1} caracteres.")]
 public string? Genero { get; set; }

 public bool IsAvailable { get; set; } = true;
 }
}