using System;

namespace BecasCore.Entities
{
    public class HistorialEstado
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string? EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; } = string.Empty;
        public string? Motivo { get; set; }
        public Guid? UsuarioId { get; set; }
        public DateTime FechaCambio { get; set; }

        // Navegación
        public virtual Solicitud? Solicitud { get; set; }
        public virtual UsuarioInterno? Usuario { get; set; }  // ✅ Usar UsuarioInterno
    }
}