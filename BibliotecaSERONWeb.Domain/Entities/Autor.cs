using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Entities
{
 public class Autor
 {
 public int Id { get; set; }

 [Required]
 [StringLength(150)]
 public string Nombre { get; set; } = string.Empty;

 [StringLength(500)]
 public string? Biografia { get; set; }

 // Relación: Un autor tiene muchos libros
 public ICollection<Libro> Libros { get; set; } = new List<Libro>();
 }
}