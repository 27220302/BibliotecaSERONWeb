using AutoMapper;
using BibliotecaSERONWeb.Domain.Dtos;
using BibliotecaSERONWeb.Domain.Entities;

namespace BibliotecaSERONWeb.Mapping
{
 public class MappingProfile : Profile
 {
 public MappingProfile()
 {
 CreateMap<Libro, LibroDto>()
 .ForMember(dest => dest.AutorNombre, opt => opt.MapFrom(src => src.Autor != null ? src.Autor.Nombre : string.Empty))
 .ForMember(dest => dest.Ano, opt => opt.MapFrom(src => src.FechaPublicacion.HasValue ? src.FechaPublicacion.Value.Year :0))
 .ForMember(dest => dest.Genero, opt => opt.MapFrom(src => src.Genero ?? string.Empty))
 .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => true));

 CreateMap<CreateLibroDto, Libro>();
 CreateMap<UpdateLibroDto, Libro>();
 CreateMap<Libro, UpdateLibroDto>();
 }
 }
}