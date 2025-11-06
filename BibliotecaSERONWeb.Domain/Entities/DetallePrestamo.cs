using System.ComponentModel.DataAnnotations;

namespace BibliotecaSERONWeb.Domain.Entities
{
 public class DetallePrestamo
 {
 public int Id { get; set; }

 public int PrestamoId { get; set; }
 public Prestamo? Prestamo { get; set; }

 // Libro asociado
 public int LibroId { get; set; }
 public Libro? Libro { get; set; }

 [Range(1,9999)]
 public int Cantidad { get; set; } =1;
 }
}