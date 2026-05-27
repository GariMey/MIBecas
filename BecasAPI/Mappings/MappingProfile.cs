using AutoMapper;
using BecasCore.Entities;
using BecasDTOs.Solicitud;
using BecasDTOs.Estudiante;

namespace BecasAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Estudiante mappings
            CreateMap<Estudiante, EstudianteDto>();
            CreateMap<CreateEstudianteDto, Estudiante>();
            CreateMap<UpdateEstudianteDto, Estudiante>();

            // Solicitud mappings
            CreateMap<Solicitud, SolicitudDto>()
                .ForMember(dest => dest.Estudiante, opt => opt.MapFrom(src => src.Estudiante));
            CreateMap<CreateSolicitudDto, Solicitud>();
            CreateMap<UpdateSolicitudDto, Solicitud>();

            // Datos Academicos
            CreateMap<DatosAcademicosDto, DatosAcademico>();
            CreateMap<DatosAcademico, DatosAcademicosDto>();

            // Datos Socioeconomicos
            CreateMap<DatosSocioeconomicosDto, DatosSocioeconomico>();
            CreateMap<DatosSocioeconomico, DatosSocioeconomicosDto>();

            // Datos Complementarios
            CreateMap<DatosComplementariosDto, DatosComplementario>();
            CreateMap<DatosComplementario, DatosComplementariosDto>();
        }
    }
}