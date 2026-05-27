using System;

namespace BecasCore.Entities
{
    public class Subsanacion
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Estado { get; set; } = "Pendiente";
        public DateTime FechaSolicitud { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaResolucion { get; set; }

        // Navegación
        public virtual Solicitud? Solicitud { get; set; }
    }
}