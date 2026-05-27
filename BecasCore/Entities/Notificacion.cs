using System;

namespace BecasCore.Entities
{
    public class Notificacion
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string Canal { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Asunto { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string EstadoEnvio { get; set; } = "Pendiente";
        public DateTime? FechaLimiteSubsanacion { get; set; }
        public bool RecordatorioEnviado { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Navegación
        public virtual Solicitud? Solicitud { get; set; }
    }
}