using System;

namespace BecasCore.Entities
{
    public class Documento
    {
        public Guid Id { get; set; }
        public Guid SolicitudId { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaAlmacenamiento { get; set; } = string.Empty;
        public string Formato { get; set; } = string.Empty;
        public long TamanoBytes { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public bool? Legible { get; set; }
        public bool? Autentico { get; set; }
        public DateTime? FechaVigencia { get; set; }
        public string? OcrTextoExtraido { get; set; }
        public string? MetadataSospechosa { get; set; }
        public Guid? AnalistaRevisorId { get; set; }
        public DateTime FechaCarga { get; set; }
        public DateTime? FechaRevision { get; set; }

        // Navegación
        public virtual Solicitud? Solicitud { get; set; }
    }
}