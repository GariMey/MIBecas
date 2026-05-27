using System;
using System.Collections.Generic;

namespace BecasCore.Entities
{
    public class Solicitud
    {
        public Guid Id { get; set; }
        public Guid EstudianteId { get; set; }
        public string Estado { get; set; } = "Borrador";
        public string? SubEstado { get; set; }
        public byte Prioridad { get; set; } = 0;
        public string? MotivoEstado { get; set; }
        public string? FirmaDigital { get; set; }
        public DateTime? FechaFirma { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Relaciones
        public virtual Estudiante? Estudiante { get; set; }
        public virtual DatosAcademico? DatosAcademicos { get; set; }
        public virtual DatosSocioeconomico? DatosSocioeconomicos { get; set; }
        public virtual DatosComplementario? DatosComplementarios { get; set; }
        public virtual Expediente? Expediente { get; set; }
        public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();
        public virtual ICollection<HistorialEstado> HistorialEstados { get; set; } = new List<HistorialEstado>();
        public virtual ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
        public virtual ICollection<Subsanacion> Subsanaciones { get; set; } = new List<Subsanacion>();
    }
}