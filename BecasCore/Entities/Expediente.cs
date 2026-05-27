using System;

namespace BecasCore.Entities
{
    public class Expediente
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string? ClasificacionFinal { get; set; }
        public string? NotasInternas { get; set; }
        public bool Validado { get; set; }
        public DateTime? FechaValidacion { get; set; }
        public Guid? AnalistaId { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Navegación
        public virtual Solicitud? Solicitud { get; set; }
    }
}