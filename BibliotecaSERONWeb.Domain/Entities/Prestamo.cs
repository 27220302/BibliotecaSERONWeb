using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Entities
{
 public class Prestamo
 {
 public int Id { get; set; }

 public int UsuarioBibliotecaId { get; set; }
 public UsuarioBiblioteca? Usuario { get; set; }

 public DateTime FechaPrestamo { get; set; } = DateTime.UtcNow;

 [Required]
 public DateTime FechaDevolucionEsperada { get; set; }

 public DateTime? FechaDevolucionReal { get; set; }

 // Multa acumulada por retraso
 [Range(0,99999.99)]
 public decimal? Multa { get; set; }

 // Relación: un préstamo tiene muchos detalles
 public ICollection<DetallePrestamo> Detalles { get; set; } = new List<DetallePrestamo>();
 }
}