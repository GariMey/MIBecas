using System;

namespace BecasCore.Entities
{
    public class DatosAcademico
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string Carrera { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public string Facultad { get; set; } = string.Empty;
        public decimal PromedioDeclarado { get; set; }
        public decimal? PromedioErp { get; set; }
        public int? CreditosAprobados { get; set; }
        public string? EstadoAcademico { get; set; }
        public string? HistorialDisciplinario { get; set; }
        public bool DiscrepanciaPromedio { get; set; }
        public DateTime? FechaConsultaErp { get; set; }
        public byte IntentosErp { get; set; }

        public virtual Solicitud? Solicitud { get; set; }
    }
}