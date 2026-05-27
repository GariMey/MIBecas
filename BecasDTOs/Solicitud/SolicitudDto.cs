using System;
using System.Collections.Generic;
using BecasDTOs.Estudiante;

namespace BecasDTOs.Solicitud
{
    public class SolicitudDto
    {
        public Guid Id { get; set; }
        public Guid EstudianteId { get; set; }
        public EstudianteDto? Estudiante { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? SubEstado { get; set; }
        public byte Prioridad { get; set; }
        public string? MotivoEstado { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DatosAcademicosDto? DatosAcademicos { get; set; }
        public DatosSocioeconomicosDto? DatosSocioeconomicos { get; set; }
        public DatosComplementariosDto? DatosComplementarios { get; set; }
    }

    public class CreateSolicitudDto
    {
        public Guid EstudianteId { get; set; }
        public DatosAcademicosDto DatosAcademicos { get; set; } = new();
        public DatosSocioeconomicosDto DatosSocioeconomicos { get; set; } = new();
        public DatosComplementariosDto DatosComplementarios { get; set; } = new();
    }

    public class UpdateSolicitudDto
    {
        public Guid Id { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? SubEstado { get; set; }
        public byte Prioridad { get; set; }
        public string? MotivoEstado { get; set; }
    }

    public class DatosAcademicosDto
    {
        public string Carrera { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public string Facultad { get; set; } = string.Empty;
        public decimal PromedioDeclarado { get; set; }
        public int? CreditosAprobados { get; set; }
    }

    public class DatosSocioeconomicosDto
    {
        public decimal IngresoFamiliar { get; set; }
        public byte NumDependientes { get; set; }
        public string TipoVivienda { get; set; } = string.Empty;
        public decimal GastosMensuales { get; set; }
        public string SituacionLaboral { get; set; } = string.Empty;
    }

    public class DatosComplementariosDto
    {
        public string? ActividadesExtracurriculares { get; set; }
        public string? CondicionesMedicas { get; set; }
        public string TipoDiscapacidad { get; set; } = "ninguna";
        public string? Meritos { get; set; }
    }
}