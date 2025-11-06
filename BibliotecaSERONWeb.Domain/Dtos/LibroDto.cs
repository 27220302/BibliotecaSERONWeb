using System;

namespace BibliotecaSERONWeb.Domain.Dtos
{
 public class LibroDto
 {
 public int Id { get; set; }
 public string Titulo { get; set; } = string.Empty;
 public string AutorNombre { get; set; } = string.Empty;
 public int Ano { get; set; }
 public string Genero { get; set; } = string.Empty;
 public bool IsAvailable { get; set; }
 }
}